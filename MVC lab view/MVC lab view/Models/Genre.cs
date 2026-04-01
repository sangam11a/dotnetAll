using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;

namespace MVC_lab_view.Models
{
    public class Genre
    {
        public virtual int GenreId
        {
            get;
            set;
        }
        public virtual string Name
        {
            get;
            set;
        }
        public virtual string Description
        {
            get;
            set;
        }
        public virtual List<Album> Albums
        {
            get;
            set;
        }
    }
}