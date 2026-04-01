using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Project2.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public List<OrderItem> OrderItems { get; set; }
        public decimal TotalAmount
        {
            get { return OrderItems?.Sum(item => item.Quantity * item.UnitPrice) ?? 0; }
        }
    }
}