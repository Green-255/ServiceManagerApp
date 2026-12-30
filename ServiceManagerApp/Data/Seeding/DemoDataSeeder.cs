using Microsoft.EntityFrameworkCore;
using ServiceManagerApp.Models.Entities;
using ServiceManagerApp.Models.Enums;

namespace ServiceManagerApp.Data.Seeding;

public static class DemoDataSeeder
{
    public const string WorkerReference = "WIT-DEMO-000001";
    public const string RequestReference = "REQ-DEMO-000001";
    public const string ServiceReference = "WO-DEMO-000001";

    public const string WorkerEmail = "worker@demo.example";

    public static void Seed(DbContext context)
    {
        var department = context.Set<Department>()
            .Include(d => d.JobRoles)
            .Single(d => d.Name == "Maintenance");

        var worker = context.Set<Worker>()
            .FirstOrDefault(w => w.ReferenceNumber == WorkerReference);

        var request = context.Set<ServiceRequest>()
            .FirstOrDefault(r => r.ReferenceNumber == RequestReference);

        var service = context.Set<Service>()
            .FirstOrDefault(s => s.ReferenceNumber == ServiceReference);

        AddMissingData(context, department, worker, request, service);

        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken ct)
    {
        var department = await context.Set<Department>()
            .Include(d => d.JobRoles)
            .SingleAsync(d => d.Name == "Maintenance", ct);

        var worker = await context.Set<Worker>()
            .FirstOrDefaultAsync(w => w.ReferenceNumber == WorkerReference, ct);

        var request = await context.Set<ServiceRequest>()
            .FirstOrDefaultAsync(r => r.ReferenceNumber == RequestReference, ct);

        var service = await context.Set<Service>()
            .FirstOrDefaultAsync(s => s.ReferenceNumber == ServiceReference, ct);

        AddMissingData(context, department, worker, request, service);

        await context.SaveChangesAsync(ct);
    }

    private static void AddMissingData(
        DbContext context,
        Department department,
        Worker? worker,
        ServiceRequest? request,
        Service? service)
    {
        if (worker == null)
        {
            worker = new Worker
            {
                ReferenceNumber = WorkerReference,
                Name = "John Smith",
                Email = WorkerEmail,
                Department = department,
                JobRole = department.JobRoles.Single(
                    jr => jr.Name == "Electrician"),
                SkillLevel = SkillLevel.Advanced,
                AvailabilityStatus = AvailabilityStatus.Available
            };

            context.Add(worker);
        }

        if (request == null)
        {
            request = new ServiceRequest
            {
                ReferenceNumber = RequestReference,
                Title = "Electrical system inspection",
                Description = "Inspect the building's electrical installations.",
                ServiceRequestType = ServiceRequestType.NewService,
                Status = ServiceRequestStatus.Accepted,
                CreatedAtUtc = DateTime.UtcNow,
                RequestedDueUtc = DateTime.UtcNow.AddDays(7)
            };

            context.Add(request);
        }

        if (service == null)
        {
            service = new Service
            {
                ReferenceNumber = ServiceReference,
                Title = "Building electrical inspection",
                Description = "Inspect electrical installations and identify potential faults.",
                ServiceRequest = request,
                Status = ServiceStatus.Scheduled,
                Priority = ServicePriority.Medium,
                Location = "Building A",
                Duration = TimeSpan.FromHours(2),
                DueAtUtc = request.RequestedDueUtc,
                SkillLevel = SkillLevel.Advanced,
                Cost = 150m,
                Workers = [worker]
            };

            context.Add(service);
        }
    }
}