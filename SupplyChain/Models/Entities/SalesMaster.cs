using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplyChain.Models.Entities
{
    public class SalesMaster
    {
        [Key]
        public int Id { get; set; }
        public string InvoiceNo { get; set; }

        public int? CustomerId { get; set; } 
        public string? GuestCustomerName { get; set; }

        public DateTime SaleDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetPayable { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DueAmount { get; set; }

        
        public string? PaymentMethod { get; set; }
        public string Status { get; set; } = "Completed"; // Default to Completed

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

     
        public virtual ICollection<SalesDetail>? SalesDetails { get; set; }
    }
}