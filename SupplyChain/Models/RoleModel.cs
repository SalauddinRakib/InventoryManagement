using Microsoft.AspNetCore.Identity;

namespace SupplyChain.Models
{
    public class RoleModel : IdentityRole<int>
    {
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<User> ?Users { get; set; }
    }
}
