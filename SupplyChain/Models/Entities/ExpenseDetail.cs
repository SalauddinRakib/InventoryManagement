using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class ExpenseDetail
    {
        [Key]
        public int Id { get; set; }

        public int ExpenseId { get; set; }

        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [ForeignKey("ExpenseId")]
        public virtual Expense? Expense { get; set; }
    }
}
