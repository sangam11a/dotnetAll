using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;//For importing namespace DbSet
namespace codeFirst1.Models
{
    public class MusicStoredbContext : DbContext
    {
        public DbSet<Album> Albums { get; set; }    
        public DbSet <Artist> Artists { get; set; }  
        public DbSet<Genre> Genres { get; set; }    
    }
}