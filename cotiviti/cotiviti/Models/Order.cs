using System.ComponentModel.DataAnnotations;

namespace cotiviti.Models
{
    public class Order
    {
        [Key]
        [Required]
        public virtual int OrderId { get; set; }
        [Required]
        public virtual int MenuId { get; set; }
        [Required]
        public virtual int Quantity { get; set; }
        [Required]
        public virtual decimal Price { get; set; } 
        [Required]

        public virtual decimal Discount { get; set; }=decimal.Zero;
        [Required]

        public virtual decimal Total { get; set; } 

    }
}
