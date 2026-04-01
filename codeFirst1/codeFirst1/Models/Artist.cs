using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace codeFirst1.Models
{
    public class Artist
    {
        public int ArtistId { get; set; }
        [Display(Name = "Artist")]
        public string Name {
            get; set;
        }
        public List<Album> Albums { get; set; }
    }
}