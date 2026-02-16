using System.ComponentModel.DataAnnotations;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public enum ClientType { Individual, Company }

    public class Client
    {
        public int Id { get; set; }
        
        public ClientType Type { get; set; }
        
        // Для физических лиц
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        
        // Для компаний
        public string? CompanyName { get; set; }
        public string? INN { get; set; } // ИНН
        
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;
        
        [Required]
        [Phone(ErrorMessage = "Invalid phone format")]
        public string Phone { get; set; } = null!;
        
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        
        // Навигационное свойство для бронирований
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        
        // Навигационное свойство для контактных лиц (для компаний)
        public ICollection<ContactPerson> ContactPersons { get; set; } = new List<ContactPerson>();
    }
}