using ServiceManagerApp.Models.Enums;

namespace ServiceManagerApp.Models.ViewModels.Workers
{
    public class WorkerIndexViewModel
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? JobRoleName { get; set; }
        public string? SkillLevel { get; set; }
        public string AvailabilityStatus { get; set; } = string.Empty;
    }
}
