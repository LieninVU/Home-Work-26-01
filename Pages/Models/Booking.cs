using System.ComponentModel.DataAnnotations;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public enum BookingStatus { Confirmed, AwaitingPayment, Cancelled, Completed }
    
    public class Booking
    {
        public int Id { get; set; }
        
        [Required]
        public int ClientId { get; set; }
        
        [Required]
        public int WorkspaceId { get; set; }
        
        [Required]
        public DateTime StartDateTime { get; set; }
        
        [Required]
        public DateTime EndDateTime { get; set; }
        
        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
        
        public decimal TotalCost { get; set; }
        
        // Навигационные свойства
        public Client Client { get; set; } = null!;
        public Workspace Workspace { get; set; } = null!;
        
        // Навигационное свойство для платежей
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        
        // Метод для расчета общей стоимости
        public void CalculateTotalCost()
        {
            if (EndDateTime <= StartDateTime)
            {
                TotalCost = 0;
                return;
            }
            
            var duration = EndDateTime - StartDateTime;
            // Предполагаем, что стоимость указана за час
            var hours = Math.Ceiling(duration.TotalHours);
            TotalCost = (decimal)hours * Workspace.CostPerHour;
        }
        
        // Метод для проверки конфликта времени
        public bool HasTimeConflict(IEnumerable<Booking> existingBookings)
        {
            return existingBookings.Any(b => 
                b.WorkspaceId == WorkspaceId &&
                b.Id != Id && // Исключаем текущее бронирование при проверке
                ((StartDateTime < b.EndDateTime && EndDateTime > b.StartDateTime))
            );
        }
    }
}