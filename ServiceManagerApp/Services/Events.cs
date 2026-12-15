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

        public async void ServiceCompletedEvent (int requestId)
        {
            bool containsIncomplete = await _context.Services
                .Where(s => s.ServiceRequestId == requestId)
                .AnyAsync(s => s.Status != ServiceStatus.Completed);

            if (containsIncomplete)
                return;

            var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

            serviceRequest?.Status = ServiceRequestStatus.Completed;

            await _context.SaveChangesAsync();
        }

        public async void ServiceLinkedToCompletedRequestEvent(int requestId)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(requestId);

            if (serviceRequest?.Status != ServiceRequestStatus.Completed)
                return;

            serviceRequest?.Status = ServiceRequestStatus.Accepted;

            await _context.SaveChangesAsync();
        }
    }
}
