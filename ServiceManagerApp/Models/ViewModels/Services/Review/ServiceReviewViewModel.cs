using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceManagerApp.Models.Entities;
using ServiceManagerApp.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceManagerApp.Models.ViewModels.Services.Review
{
    public class ServiceReviewViewModel
    {
        public int Id { get; set; }
        public string? ReferenceNumber { get; set; }
        public ServiceRequestSelectionDetailsViewModel? ServiceRequest { get; set; }
        public DateTime? DueAtUtc { get; set; }
        public int DurationHours { get; set; }
        public int DurationMinutes { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;
        public ServicePriority Priority { get; set; } = ServicePriority.None;
        public List<int> WorkerIds { get; set; } = [];
        public List<ServiceReviewWorkerViewModel> Workers { get; set; } = [];
        public SkillLevel? SkillLevel { get; set; }

        //[Required(ErrorMessage = "Service needs a thourough description.")]
        //[StringLength(300, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Cost { get; set; } = decimal.Zero;
    }
}
