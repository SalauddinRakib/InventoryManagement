using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class Lot
    {
        [Key]
        public int Id { get; set; }

        public string LotNumber { get; set; } 

        public int ProductId { get; set; }

        
        public int PurchaseDetailId { get; set; }

        public DateTime? ManufacturingDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; } 

        [Column(TypeName = "decimal(18,2)")]
        public decimal MRP { get; set; } 

      
        public string? QRCodeData { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [ForeignKey("PurchaseDetailId")]
        public virtual PurchaseDetail? PurchaseDetail { get; set; }

        public virtual Stock Stock { get; set; }
    }
}
