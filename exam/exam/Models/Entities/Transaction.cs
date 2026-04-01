using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace exam.Models.Entities
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } // income, expense, transfer
        public string ReferenceType { get; set; } // invoice, purchase
        public Guid? ReferenceId { get; set; }
        public DateTime CreatedAt { get; set; }

        // FK
        public Guid BusinessId { get; set; }
        public Business Business { get; set; }

        // Navigation
        public ICollection<Ledger> Ledgers { get; set; }
    }
}
