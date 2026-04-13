using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }

      
        public int LotId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal InitialQty { get; set; }

   
        [Column(TypeName = "decimal(18,4)")]
        public decimal SoldQty { get; set; }

        
        [Column(TypeName = "decimal(18,4)")]
        public decimal SalesReturnQty { get; set; }


        [Column(TypeName = "decimal(18,4)")]
        public decimal PurchaseReturnQty { get; set; }

       
        [Column(TypeName = "decimal(18,4)")]
        public decimal DamagedQty { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal WastageQty { get; set; }

        
        [Column(TypeName = "decimal(18,4)")]
        public decimal AvailableQty { get; set; }

        
        public bool IsStockOut { get; set; } = false;

        [ForeignKey("LotId")]
        public virtual Lot? Lot { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        
        [ForeignKey("StockId")]
        public virtual Stock? stock { get; set; }
    }
}
