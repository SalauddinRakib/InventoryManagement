using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization; 

namespace SupplyChain.Models.Entities
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; } 

        
        public int? ParentId { get; set; }

        [ForeignKey("ParentId")]
        [JsonIgnore] 
        public virtual Category? Parent { get; set; }

        public virtual ICollection<Category>? SubCategories { get; set; }
    }
}