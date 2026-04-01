using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace exam.Models.Entities
{
    public class Business
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BusinessId { get; set; }
        public string BusinessName { get; set; }
        public DateTime CreatedAt { get; set; }

        // FK
        public Guid OwnerId { get; set; }
        public Login Owner { get; set; }

        // Navigation
        public ICollection<Account> Accounts { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<Invoice> Invoices { get; set; }

    }
}
