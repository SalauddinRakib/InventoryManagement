using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class SalesPriceConfig
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatPercentage { get; set; } // 5%, 15%

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalesCommission { get; set; } // Salesman commission

        [Column(TypeName = "decimal(18,2)")]
        public decimal SpecialCommission { get; set; } // Shop owner/Special discount
    }
}
