using System.ComponentModel.DataAnnotations;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public enum WorkspaceType { OpenHall, MeetingRoom, PrivateOffice }
    
    public class Workspace
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = null!;
        
        public WorkspaceType Type { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1")]
        public int Capacity { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "Cost must be non-negative")]
        public decimal CostPerHour { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Навигационные свойства
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<WorkspaceEquipment> WorkspaceEquipments { get; set; } = new List<WorkspaceEquipment>();
    }
}