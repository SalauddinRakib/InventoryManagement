using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class SalesReturn
    {
        [Key]
        public int Id { get; set; }
        public int SalesDetailId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal ReturnQty { get; set; }


       
        [ForeignKey("SalesDetailId")]
        public virtual SalesDetail? SalesDetail { get; set; }


        public string Reason { get; set; }
        public DateTime ReturnDate { get; set; } = DateTime.Now;
    }
}
