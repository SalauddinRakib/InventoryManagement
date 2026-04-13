using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class PurchaseReturn
    {
        [Key]
        public int Id { get; set; }
        public int PurchaseDetailId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal ReturnQty { get; set; }



        [ForeignKey("PurchaseDetailId")]
        public virtual PurchaseDetail? PurchaseDetail { get; set; }



        public string Reason { get; set; }
        public DateTime ReturnDate { get; set; } = DateTime.Now;
    }
}
