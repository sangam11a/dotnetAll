using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Linq;
using System.Web;

namespace ProjectMVC.Models
{
    public class Menu
    {
        [Required]
        [Key]
        //[ForeignKey("Order")]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int MenuId { get; set; }
        [Required]
            public virtual string MenuName { get; set; }
        //[Required]
        //    public virtual string CategoryId { get; set; }
        [Required]
            public virtual float Price { get; set; }
        [Required]
            public virtual string MenuPhoto { get; set; }  
    }
}