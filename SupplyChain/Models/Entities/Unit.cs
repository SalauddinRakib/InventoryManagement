using System.ComponentModel.DataAnnotations;

namespace SupplyChain.Models.Entities
{
    public class Unit
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } // Example: Kilogram, Pieces
        public string ShortName { get; set; } // Example: KG, Pcs
    }
}
