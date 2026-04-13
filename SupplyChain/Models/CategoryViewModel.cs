using System.ComponentModel.DataAnnotations;

namespace SupplyChain.Models
{
    public class CategoryViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public int? ParentId { get; set; }
        
        [Display(Name = "Parent Category")]
        public string? ParentName { get; set; }
        
        public int SubCategoriesCount { get; set; }
    }
}
