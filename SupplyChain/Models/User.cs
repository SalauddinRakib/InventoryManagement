using Microsoft.AspNetCore.Identity;

using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models
{
    public class User : IdentityUser<int>
    {
        [PersonalData]
        public string ?FirstName { get; set; }
        [PersonalData]
        public string? LastName { get; set; }
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
        [PersonalData]
        public string? Address { get; set; }
        [PersonalData]
        public string? City { get; set; }
        [PersonalData]
        public string? Country { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;

      
    }
}