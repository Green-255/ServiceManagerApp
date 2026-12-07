using ServiceManagerApp.Models.Enums;

namespace ServiceManagerApp.Models.ViewModels.Services
{
    public class WorkerDetailsInServiceDetails
    {
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string SkillLevel { get; set; } = string.Empty;
    }
}
