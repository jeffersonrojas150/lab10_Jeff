using System.ComponentModel.DataAnnotations;

namespace lab11_A.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public DateTime Date { get; set; }
        public string? InvoiceNumber { get; set; }
        public float Total { get; set; }
        public bool IsActive { get; set; } = true;
    }
}