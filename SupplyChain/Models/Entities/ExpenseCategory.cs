using System.ComponentModel.DataAnnotations;

namespace SupplyChain.Models.Entities
{
    public class ExpenseCategory
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } // Shop Rent, Electricity Bill, Tea/Snacks
    }
}
