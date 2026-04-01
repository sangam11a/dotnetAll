using Microsoft.Extensions.Logging;

namespace exam.Models.Entities
{

    public class Account
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } // asset, liability, etc.

        // FK
        public Guid BusinessId { get; set; }
        public Business Business { get; set; }

        // Navigation
        public ICollection<Ledger> Ledgers { get; set; }
    }
}
