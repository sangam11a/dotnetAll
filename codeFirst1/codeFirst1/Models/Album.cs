using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace codeFirst1.Models
{
    public class Album
    {
        public int AlbumId { get; set; }
        [Display(Name = "Genre")]
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Album> Albums { get; set; }

        //[ForeignKey("ArtistId")]
        //public Artist ArtistId { get; set; }

        
    }
}