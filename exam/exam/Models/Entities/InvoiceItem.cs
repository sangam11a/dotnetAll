namespace exam.Models.Entities
{
    public class InvoiceItem
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // FK
        public Guid InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
    }

}
