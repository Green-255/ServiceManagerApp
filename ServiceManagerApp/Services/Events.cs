using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceManagerApp.Data;
using ServiceManagerApp.Models.Enums;

namespace ServiceManagerApp.Services
{
    public class Events
    {
        //private readonly IServiceCollection _services;
        private readonly ApplicationDbContext _context;
        public Events (ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task UpdateServiceRequestStatusAsync (int requestId)
        {
            bool containsIncomplete = await _context.Services
                .AnyAsync(s =>
                    s.ServiceRequestId == requestId
                    && s.Status != ServiceStatus.Completed
                    && s.Status != ServiceStatus.Cancelled
                );

            if (containsIncomplete)
                return;

            var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

            if (serviceRequest == null)
                return;

            serviceRequest.Status = ServiceRequestStatus.Completed;

            await _context.SaveChangesAsync();
        }


        public async Task UpdateServiceRequestWhenRejectingService (int requestId)
        {
            var services = await _context.Services
                .Where(s => s.ServiceRequestId == requestId)
                .ToListAsync();

            if(services.Count == 1 || services.All(s => s.Status == ServiceStatus.Cancelled))
            {
                var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

                if (serviceRequest == null)
                    return;

                serviceRequest.Status = ServiceRequestStatus.Rejected;
                await _context.SaveChangesAsync();
            }
            else
            {
                await UpdateServiceRequestStatusAsync(requestId);
            }
        }

        public async Task UpdateServiceRequestWhenDeletingService (int requestId)
        {
            var services = await _context.Services
                .Where(s => s.ServiceRequestId == requestId)
                .ToListAsync();

            if (services.Count == 0 || services.All(s => s.Status == ServiceStatus.Cancelled))
            {
                var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

                if (serviceRequest == null)
                    return;

                serviceRequest.Status = ServiceRequestStatus.Rejected;
                await _context.SaveChangesAsync();
            }
            else
            {
                await UpdateServiceRequestStatusAsync(requestId);
            }
        }


        public async Task ServiceLinkedToCompletedRequestEvent (int requestId)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

            if (serviceRequest?.Status != ServiceRequestStatus.Completed && serviceRequest?.Status != ServiceRequestStatus.Rejected)
                return;

            serviceRequest?.Status = ServiceRequestStatus.Accepted;

            await _context.SaveChangesAsync();
        }
    }
}
