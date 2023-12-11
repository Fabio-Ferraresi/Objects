using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Objects
{
    //public class Artwork : Identity
    //{
    //    public byte[]? Image { get; set; }
    //    public string? FileId { get; set; }
    //}

    public class Page:ArtContainer
    {
        public int Paper { get; set; }
        public Array? Bleed { get; set; }


    }
}



