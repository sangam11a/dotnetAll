using System.Data.Entity;
namespace cotiviti.Models
{
    public class HotelMSDbContext :DbContext
    {
        public HotelMSDbContext(): base("name=HotelMSDbContext")  {        }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Menu> Menus { get; set; }
    }
}
