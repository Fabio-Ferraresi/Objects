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

    public class Frame : ArtContainer
    {
        public PointF Location { get; set; } = new PointF();
        public Color Color { get; set; } = new Color();
        public Color Fill { get; set; } = new Color();
        public Single LineWidth { get; set; }
        public PointF Align { get; set; } = new PointF(0,0);
        public PointF Anchor { get; set; } = new PointF(0, 0);


    }
}



