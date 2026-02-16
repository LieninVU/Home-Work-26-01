using System.ComponentModel.DataAnnotations;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public enum EventType { BookingCreated, BookingStatusChanged, PaymentMade }
    
    public class EventLog
    {
        public int Id { get; set; }
        
        [Required]
        public EventType Type { get; set; }
        
        [Required]
        public string Description { get; set; } = null!;
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        public int? ClientId { get; set; }
        public int? BookingId { get; set; }
        public int? PaymentId { get; set; }
        
        // Навигационные свойства
        public Client? Client { get; set; }
        public Booking? Booking { get; set; }
        public Payment? Payment { get; set; }
    }
}