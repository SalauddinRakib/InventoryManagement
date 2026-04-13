using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class PurchaseMaster
    {
        [Key]
        public int Id { get; set; }
        public string? InvoiceNo { get; set; }
        public string? GRNo { get; set; }
        public DateTime GRDate { get; set; }

        public int SupplierId { get; set; } // FK

        public DateTime PurchaseDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }
        public string Status { get; set; }

        
        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }

        public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; }
    }
}
