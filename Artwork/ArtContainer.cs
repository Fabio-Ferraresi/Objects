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

    public class ArtContainer
    {
        public Margins? Margins { get; set; } = new Margins();
        public SizeF Size { get; set; } = new SizeF();
        public int Scale { get; set; } = 1;
        public PointF Offset { get; set; } = new PointF(0, 0);
        public SizeF Canvas { get; set; } = new SizeF();
        public RectangleF Crop { get; set; } = new RectangleF();
        public List<Artwork>? Artworks { get; set; }= new List<Artwork>();
        public List<Frame>? Frames { get; set; } = new List<Frame>();


    }

    public class Margins 
    {
    public int top { get; set; }
    public int left { get; set; }
    public int bottom { get; set; }
    public int right { get; set; }
    }

}



