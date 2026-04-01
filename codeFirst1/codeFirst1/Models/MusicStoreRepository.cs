using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace codeFirst1.Models
{
    public class MusicStoreRepository
    {
        public List<Album> GetAlbums()
        {
            MusicStoredbContext dbContext = new MusicStoredbContext();
            return dbContext.Albums.Include("Genre").Include("Artist").ToList();
        }
    }
}