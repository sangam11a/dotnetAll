using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using ProjectMVC.Models;

namespace ProjectMVC.Context
{
    public class HotelManagementContext : DbContext
    {
        public HotelManagementContext() : base("HotelManagementContext")
        {

        }
        public DbSet<User> Users { get; set; }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<Order> Orders { get; set; }
        
    }
}