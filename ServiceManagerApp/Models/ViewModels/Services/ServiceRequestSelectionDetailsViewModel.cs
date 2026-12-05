namespace ServiceManagerApp.Models.ViewModels.Services
{
    public class ServiceRequestSelectionDetailsViewModel
    {
        public int Id { get; set; }
        public string? ReferenceNumber { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
