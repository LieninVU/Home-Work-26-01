using System.ComponentModel.DataAnnotations;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public enum EquipmentType { Projector, Whiteboard, CoffeeMachine, Printer, Scanner, Phone, AirConditioner, Internet }
    
    public class Equipment
    {
        public int Id { get; set; }
        
        [Required]
        public EquipmentType Type { get; set; }
        
        public string? Description { get; set; }
        
        // Навигационное свойство
        public ICollection<WorkspaceEquipment> WorkspaceEquipments { get; set; } = new List<WorkspaceEquipment>();
    }
    
    // Вспомогательная сущность для связи многие-ко-многим
    public class WorkspaceEquipment
    {
        public int WorkspaceId { get; set; }
        public Workspace Workspace { get; set; } = null!;
        
        public int EquipmentId { get; set; }
        public Equipment Equipment { get; set; } = null!;
    }
}