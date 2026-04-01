namespace exam.Models.Entities
{
    public class Invoice
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } // unpaid, paid

        // FK
        public Guid BusinessId { get; set; }
        public Business Business { get; set; }

        // Navigation
        public ICollection<InvoiceItem> InvoiceItems { get; set; }
    }
}
