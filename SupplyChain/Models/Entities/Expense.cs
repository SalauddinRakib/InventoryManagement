using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }

        public int ExpenseCategoryId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public string? CommonDescription { get; set; } 
        public DateTime Date { get; set; } = DateTime.Now;
        public string ExpenseBy { get; set; }

        [ForeignKey("ExpenseCategoryId")]
        public virtual ExpenseCategory? ExpenseCategory { get; set; }

        public virtual ICollection<ExpenseDetail> ExpenseDetails { get; set; } = new List<ExpenseDetail>();
    }
}
