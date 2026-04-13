using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Code { get; set; }

        public int AlertQuantity { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? VatPercentage { get; set; }
        public decimal? SalesCommission { get; set; }
        public decimal? SpecialCommission { get; set; }

      
        public int CategoryId { get; set; }
        public int UnitId { get; set; }

       

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }


        [ForeignKey("UnitId")]
        public virtual Unit? Unit { get; set; }
    }
}