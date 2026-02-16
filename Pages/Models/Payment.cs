using System.ComponentModel.DataAnnotations;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public enum PaymentStatus { Successful, Pending, Rejected }
    public enum PaymentMethod { Card, Cash, Transfer }
    
    public class Payment
    {
        public int Id { get; set; }
        
        [Required]
        public int BookingId { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal Amount { get; set; }
        
        [Required]
        public PaymentMethod Method { get; set; }
        
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        
        // Навигационное свойство
        public Booking Booking { get; set; } = null!;
    }
}