using System.ComponentModel.DataAnnotations;

namespace exam.Models.Entities
{
    public class Ledger
    {
        [Key]
        public Guid LedgerId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public DateTime EntryDate { get; set; }
        public Guid AccountId { get; set; }
        public Account Account { get; set; }
        public Guid TransactionId { get; set; }
        public Transaction Transaction { get; set; }
    }
}
