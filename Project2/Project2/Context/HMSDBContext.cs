using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
namespace Project2.Context
{
    public class HMSDBContext : DbContext
    {
        public HMSDBContext() : base("HMSDBContext") { }

        public System.Data.Entity.DbSet<Project2.Models.User> Users { get; set; }

        public System.Data.Entity.DbSet<Project2.Models.Menu> Menus { get; set; }

        public System.Data.Entity.DbSet<Project2.Models.Order> Orders { get; set; }
        public System.Data.Entity.DbSet<Project2.Models.OrderItem> OrderItems { get; set; }
    }
}