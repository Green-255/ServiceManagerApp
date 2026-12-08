using ServiceManagerApp.Models.Entities;
using ServiceManagerApp.Models.Enums;

namespace ServiceManagerApp.Models.ViewModels.Services
{
    public class ServiceIndexListViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public ServicePriority Priority { get; set; } = ServicePriority.None;
        public ServiceStatus Status { get; set; }
        public DateTime? DueAtUtc { get; set; }
        public ServiceRequest ServiceRequest { get; set; } = null!;

    }
}
