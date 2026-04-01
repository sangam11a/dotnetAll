using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace cotiviti.Models
{
    public class Menu
    {
        [Key]
        [Required]
        public virtual Guid MenuId { get; set; }
        [Required]
        public virtual string MenuName { get; set; } = string.Empty;
        [Required]
        public virtual float Price { get; set; }
        [Required]
        public virtual int CategoryId { get; set; }
    }
}
