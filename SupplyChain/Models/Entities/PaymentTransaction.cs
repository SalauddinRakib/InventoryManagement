using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class PaymentTransaction
    {
        [Key]
        public int Id { get; set; }

        public string TrxId { get; set; } 

        public TransactionType Type { get; set; }

       
        public int? SalesMasterId { get; set; }
        public int? PurchaseMasterId { get; set; }
        public int? CustomerId { get; set; }
        public int? SupplierId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentMethod { get; set; } 
        public string? Note { get; set; }

        public string CreatedBy { get; set; } 

    
        [ForeignKey("SalesMasterId")]
        public virtual SalesMaster? SalesMaster { get; set; }

        [ForeignKey("PurchaseMasterId")]
        public virtual PurchaseMaster? PurchaseMaster { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }
    }
}
