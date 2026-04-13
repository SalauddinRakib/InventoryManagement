using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class PurchaseDetail
    {
        [Key]
        public int Id { get; set; }

        public int PurchaseMasterId { get; set; }
        public int ProductId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Quantity { get; set; } 

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitCost { get; set; } 

        [Column(TypeName = "decimal(18,2)")]
        public decimal MRP { get; set; } 

       
        public virtual Lot? Lot { get; set; }

        [ForeignKey("PurchaseMasterId")]
        public virtual PurchaseMaster? PurchaseMaster { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
