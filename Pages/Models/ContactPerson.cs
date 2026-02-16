using System.ComponentModel.DataAnnotations;

namespace Asp.Net_26._01Without_LLM.Pages.Models
{
    public class ContactPerson
    {
        public int Id { get; set; }
        
        [Required]
        public int ClientId { get; set; }
        
        [Required]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = null!;
        
        [Required]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        public string LastName { get; set; } = null!;
        
        public string? MiddleName { get; set; }
        
        public string? Position { get; set; }
        
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;
        
        [Required]
        [Phone(ErrorMessage = "Invalid phone format")]
        public string Phone { get; set; } = null!;
        
        // Навигационное свойство
        public Client Client { get; set; } = null!;
    }
}