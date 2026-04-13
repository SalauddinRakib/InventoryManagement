using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class SalesDetail
    {
        [Key]
        public int Id { get; set; }

        public int SalesMasterId { get; set; }
        public int ProductId { get; set; }
        public int StockId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

       
        [ForeignKey("SalesMasterId")]
        public virtual SalesMaster? SalesMaster { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [ForeignKey("StockId")]
        public virtual Stock? Stock { get; set; }
    }
}