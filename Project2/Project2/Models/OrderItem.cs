using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project2.Models
{
    public class OrderItem
    {
            public int Id { get; set; }
            public int MenuItemId { get; set; }
            public string MenuItemName { get; set; }
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
        
    }
}