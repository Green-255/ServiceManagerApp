using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceManagerApp.Authorization;
using ServiceManagerApp.Data;
using ServiceManagerApp.Models.Entities;
using ServiceManagerApp.Models.Enums;
using ServiceManagerApp.Models.ViewModels.Services;
using ServiceManagerApp.Models.ViewModels.Services.Review;
using ServiceManagerApp.Utilities;
using ServiceManagerApp.Services;

namespace ServiceManagerApp.Controllers;

[Authorize(Roles = AppRoles.Administrator + "," + AppRoles.Worker)]
public class ServiceController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly LookupService _lookup;
    private readonly Events _events;
    private static readonly ServiceStatus[] UnreviewedStatuses =
        {
            ServiceStatus.NeedsReview,
            ServiceStatus.Draft,
        };

    public ServiceController(ApplicationDbContext context, LookupService lookup, Events events)
    {
        _context = context;
        _lookup = lookup;
        _events = events;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var services = await _context.Services
            .AsNoTracking()
            .OrderBy(s => s.Status == ServiceStatus.Completed)
            .ThenBy(s => s.Status == ServiceStatus.Cancelled)
            .ThenByDescending(s => s.Priority)
            .ThenBy(s => s.DueAtUtc)
            .Select(s => new ServiceIndexListViewModel
            {
                Id = s.Id,
                Title = s.Title,
                ServiceRequest = s.ServiceRequest!,
                ReferenceNumber = s.ReferenceNumber,
                Status = s.Status,
                DueAtUtc = s.DueAtUtc,
                Priority = s.Priority,
            })
            .ToListAsync();

        var allServices = new List<ServiceIndexListViewModel>();
        var needReviewServices = new List<ServiceIndexListViewModel>();

        foreach (var service in services)
        {

            if (UnreviewedStatuses.Contains(service.Status)){
                needReviewServices.Add(service);
            }
            else
            {
                allServices.Add(service);
            }
        }

        var servicesViewModel = new ServiceIndexViewModel
        {
            AllServices = allServices,
            ServicesNeedingReview = needReviewServices
        };

        return View(servicesViewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new ServiceCreateViewModel
        {
            Workers = await _context.Workers
            .Select(w => new ServiceReviewWorkerViewModel
            {
                Id = w.Id,
                Name = w.Name,
                SkillLevel = w.SkillLevel.ToString()!,
                IsSelected = false
            })
            .ToListAsync(),

            AvailableRequests = await _lookup.GetServiceRequestsAsync()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceCreateViewModel newService)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please correct the highlighted fields.";
            return View(newService);
        }

        int? requestId;

        if (newService.ServiceRequestId != null)
        {
            requestId = newService.ServiceRequestId;
            await _events.ServiceLinkedToCompletedRequestEvent(requestId.Value);
        }
        else
        {
            requestId = null;
        }

        var workers = await _context.Workers
            .Where(w => newService.WorkerIds.Contains(w.Id))
            .ToListAsync();

        var serviceToAdd = new Service
        {
            /// EF Core uses this foreign key to establish the relationship with the existing ServiceRequest.
            /// There is no need to retrieve the entire entity simply to establish the relationship.
            ServiceRequestId = requestId,

            Status = ServiceStatus.Draft,
            DueAtUtc = newService.DueAtUtc,
            Duration = DateTimeHelper.CalculateDuration(newService.DurationHours, newService.DurationMinutes),
            Location = newService.Location,
            Priority = newService.Priority,
            Workers  = workers,
            SkillLevel = newService.SkillLevel,
            Title = newService.Title ?? TextHelper.GenerateTitleFromDescription(newService.Description),
            Description = newService.Description,
            Cost     = newService.Cost,
        };

        _context.Services.Add(serviceToAdd);
        await _context.SaveChangesAsync();

        serviceToAdd.ReferenceNumber = ReferenceNumberGenerator.Generate("WO", serviceToAdd.Id);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Service {serviceToAdd.ReferenceNumber} was created successfully.";

        return RedirectToAction(nameof(Index));
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var serviceVM = await _context.Services
            .Where(s => s.Id == id)
            .Select(s => new ServiceEditViewModel
            {
                Id = s.Id,

                ServiceRequest = s.ServiceRequest == null
                    ? null
                    : new ServiceRequestSelectionDetailsViewModel
                    {
                        Id = s.ServiceRequest.Id,
                        ReferenceNumber = s.ServiceRequest.ReferenceNumber,
                        Title = s.ServiceRequest.Title
                    },

                ReferenceNumber = s.ReferenceNumber,
                Status = s.Status,
                DueAtUtc = s.DueAtUtc,

                DurationHours = s.Duration.HasValue
                    ? s.Duration.Value.Hours
                    : (int?)null,

                DurationMinutes = s.Duration.HasValue
                    ? s.Duration.Value.Minutes
                    : (int?)null,

                Location = s.Location,
                Priority = s.Priority,
                SkillLevel = s.SkillLevel,
                Title = s.Title,
                Description = s.Description,
                Cost = s.Cost,

                WorkerIds = s.Workers
                    .Select(w => w.Id)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (serviceVM == null)
        {
            return NotFound();
        }

        var assignedWorkerIds = serviceVM.WorkerIds;

        serviceVM.Workers = await _context.Workers
            .Select(w => new ServiceReviewWorkerViewModel
            {
                Id = w.Id,
                Name = w.Name,

                SkillLevel = w.SkillLevel.HasValue
                    ? w.SkillLevel.Value.ToString()
                    : "Not set",

                IsSelected = assignedWorkerIds.Contains(w.Id)
            })
            .ToListAsync();

        return View(serviceVM);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ServiceEditViewModel serviceEdited)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please correct the highlighted fields.";
            return View(serviceEdited);
        }

        var serviceToUpdate = await _context.Services
                    .Include(s => s.Workers)
                    .FirstOrDefaultAsync(s => s.Id == serviceEdited.Id);

        if (serviceToUpdate == null)
        {
            TempData["Error"] = "Service update was unsuccessful. Please try again.";
            return NotFound();
        }

        if (serviceEdited.ServiceRequest != null)
        {
            serviceToUpdate.ServiceRequestId = serviceEdited.ServiceRequest.Id;
            await _events.ServiceLinkedToCompletedRequestEvent(serviceEdited.ServiceRequest.Id);
        }
        else
        {

            serviceToUpdate.ServiceRequest = null;
        }

        var workers = await _context.Workers
            .Where(w => serviceEdited.WorkerIds.Contains(w.Id))
            .ToListAsync();

        serviceToUpdate.Status = serviceEdited.Status;
        serviceToUpdate.DueAtUtc = serviceEdited.DueAtUtc;
        serviceToUpdate.Duration = DateTimeHelper.CalculateDuration(
                serviceEdited.DurationHours, serviceEdited.DurationMinutes);
        serviceToUpdate.Priority = serviceEdited.Priority;
        serviceToUpdate.Location = serviceEdited.Location;
        serviceToUpdate.Workers = workers;
        serviceToUpdate.SkillLevel = serviceEdited.SkillLevel;
        serviceToUpdate.Title = serviceEdited.Title;
        serviceToUpdate.Description = serviceEdited.Description;
        serviceToUpdate.Cost = serviceEdited.Cost;

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Service {serviceToUpdate.ReferenceNumber} was updated successfully.";

        return RedirectToAction(nameof(Details), new {id = serviceToUpdate.Id});
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> delete(int? id)
    {
        if(id == null)
        {
            TempData["Error"] = "Not found.";
            return BadRequest();
        }

        var service = await _context.Services.FindAsync(id);
        if(service == null)
        {
            TempData["Error"] = "Not found.";
            return NotFound();
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        if(service.ServiceRequestId != null)
            await _events.UpdateServiceRequestWhenDeletingService(service.ServiceRequestId.Value);

        TempData["Warning"] = $"Service {service.ReferenceNumber} was deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if(id == null)
        {
            return BadRequest();
        }

        //var service = await _context.Services
        //    .Where(s => s.Id == id)
        //    .Select(s => new ServiceDetailsViewModel
        //    {
        //        Id = s.Id,
        //        ReferenceNumber = s.ReferenceNumber,
        //        ServiceRequest = PopulateServiceRequestDetails(s.ServiceRequest), // causes memory leak. need the method to be static
        //        Status = s.Status,
        //        DueAtUtc = s.DueAtUtc,
        //        Priority = s.Priority,
        //        Duration = s.Duration,
        //        Location = s.Location,
        //        SkillLevel = s.SkillLevel.HasValue
        //            ? s.SkillLevel.Value.ToString()
        //            : "Not set",
        //        Description = s.Description,
        //        Cost = s.Cost
        //    })
        //    .FirstOrDefaultAsync();

        var service = await _context.Services
            .Include(s => s.Workers)
            .Include(s => s.ServiceRequest)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (service == null)
        {
            return NotFound();
        }

        var viewModel = new ServiceDetailsViewModel
        {
            Id = service.Id,
            ReferenceNumber = service.ReferenceNumber,
            ServiceRequest = PopulateServiceRequestDetails(service.ServiceRequest),
            Status = service.Status,
            DueAtUtc = service.DueAtUtc,
            Priority = service.Priority,
            Duration = service.Duration,
            Location = service.Location,
            Workers = service.Workers
                .Select(w => new WorkerDetailsInServiceDetails
                {
                    Id = w.Id,
                    Name = w.Name,
                    Status = w.AvailabilityStatus.ToString(),
                    SkillLevel = w.SkillLevel?.ToString() ?? "Not set",
                })
                .ToList(),
            SkillLevel = service.SkillLevel?.ToString() ?? "Not set",
            Title = service.Title,
            Description = service.Description,
            Cost = service.Cost
        };
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Review(int? id)
    {
        if (id == null)
        {
            return BadRequest();
        }

        var service = await _context.Services
            .AsNoTracking()
            .Include(s => s.ServiceRequest)
            .Include(s => s.Workers)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (service == null)
        {
            return NotFound();
        }

        var serviceVM = await PopulateServiceRequestReviewViewModel(service);

        if (serviceVM == null)
        {
            return NotFound();
        }

        return View(serviceVM);
    }

    [HttpPost, ActionName("Review")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewAccepted(ServiceReviewViewModel serviceVM)
    {
        var service = await _context.Services
            .Include(s => s.ServiceRequest)
            .Include(s => s.Workers)
            .FirstOrDefaultAsync(s => s.Id == serviceVM.Id);

        if (service == null)
        {
            TempData["Error"] = "Not found.";
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            serviceVM = await PopulateServiceRequestReviewViewModel(service);
            TempData["Error"] = "Please correct the highlighted fields.";
            return View("Review", serviceVM);
        }

        service.DueAtUtc = serviceVM.DueAtUtc;
        service.Priority = serviceVM.Priority;
        service.Duration = DateTimeHelper.CalculateDuration(serviceVM.DurationHours, serviceVM.DurationMinutes);
        service.Location = serviceVM.Location;
        service.SkillLevel = serviceVM.SkillLevel;
        service.Title = serviceVM.Title;
        service.Description = serviceVM.Description;
        service.Cost = serviceVM.Cost;

        service.Workers = await _context.Workers
            .Where(w => serviceVM.WorkerIds.Contains(w.Id))
            .ToListAsync();

        service.Status = ServiceStatus.Scheduled;
        await _context.SaveChangesAsync();

        if (serviceVM.ServiceRequest != null)
        {
            service.ServiceRequestId = serviceVM.ServiceRequest.Id;
            await _events.ServiceLinkedToCompletedRequestEvent(serviceVM.ServiceRequest.Id);
        }


        TempData["Success"] = $"Service {service.ReferenceNumber} was accepted successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewRejected(int? id)
    {
        if (id == null)
        {
            TempData["Error"] = "Not found.";
            return BadRequest();
        }

        var serviceToReject = await _context.Services
            .Include(s => s.ServiceRequest)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (serviceToReject == null)
        {
            TempData["Error"] = "Not found.";
            return NotFound();
        }

        serviceToReject.Status = ServiceStatus.Cancelled;
        await _context.SaveChangesAsync();

        if(serviceToReject.ServiceRequest != null)
        {
            await _events.UpdateServiceRequestWhenRejectingService(serviceToReject.ServiceRequest.Id);
        }

        TempData["Warning"] = $"Service {serviceToReject.ReferenceNumber} was rejected.";

        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ServiceComplete(int? id)
    {
        if (id == null)
        {
            TempData["Error"] = "Not found.";
            return BadRequest();
        }

        var service = await _context.Services.FindAsync(id);

        if (service == null)
        {
            TempData["Error"] = "Not found.";
            return NotFound();
        }

        if (service.Status == ServiceStatus.Completed)
        {
            TempData["Warning"] = "This service has already been completed.";

            return RedirectToAction(nameof(Details), new { id = service.Id });
        }

        service.Status = ServiceStatus.Completed;
        await _context.SaveChangesAsync();

        if(service.ServiceRequestId != null)
            await _events.UpdateServiceRequestStatusAsync(service.ServiceRequestId.Value);

        TempData["Success"] = $"Service {service.ReferenceNumber} was marked as completed.";

        return RedirectToAction(nameof(Index));
    }


    private async Task<ServiceReviewViewModel> PopulateServiceRequestReviewViewModel(Service service)
    {
        var assignedWorkerIds = service.Workers
            .Select(sw => sw.Id)
            .ToList();

        var workersAvailable = await _context.Workers
            .Select(w => new ServiceReviewWorkerViewModel
            {
                Id = w.Id,
                Name = w.Name,
                SkillLevel = w.SkillLevel.HasValue
                    ? w.SkillLevel.Value.ToString()
                    : "Not set",

                Status = w.AvailabilityStatus.ToString(),
                IsSelected = assignedWorkerIds.Contains(w.Id)
            })
            .ToListAsync();


        int minutes = DateTimeHelper.GetMinutesFromTimeSpan(service.Duration);

        var serviceVM = new ServiceReviewViewModel
        {
            Id = service.Id,
            ReferenceNumber = service.ReferenceNumber,
            ServiceRequest = PopulateServiceRequestDetails(service.ServiceRequest),
            DueAtUtc = service.DueAtUtc,
            DurationHours = minutes / 60,
            DurationMinutes = minutes % 60,
            Priority = service.Priority,
            Location = service.Location,
            Workers = workersAvailable,
            SkillLevel = service.SkillLevel,
            Title = service.Title,
            Description = service.Description,
            Cost = service.Cost,
        };

        return serviceVM;
    }

    private ServiceRequestSelectionDetailsViewModel? PopulateServiceRequestDetails(ServiceRequest? sr)
    {
        return sr == null
            ? null
            : new ServiceRequestSelectionDetailsViewModel
            {
                Id = sr.Id,
                ReferenceNumber = sr.ReferenceNumber,
                Title = sr.Title,
            };
    }
}
