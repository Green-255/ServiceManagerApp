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

        public async Task UpdateServiceRequestStatusAsync(int requestId)
        {
            bool containsIncomplete = await _context.Services
                .AnyAsync(s =>
                    s.ServiceRequestId == requestId
                    && s.Status != ServiceStatus.Completed
                );

            if (containsIncomplete)
                return;

            var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

            if (serviceRequest == null)
                return;

            serviceRequest.Status = ServiceRequestStatus.Completed;

            await _context.SaveChangesAsync();
        }

        public async Task ServiceLinkedToCompletedRequestEvent(int requestId)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

            if (serviceRequest?.Status != ServiceRequestStatus.Completed)
                return;

            serviceRequest?.Status = ServiceRequestStatus.Accepted;

            await _context.SaveChangesAsync();
        }
    }
}
