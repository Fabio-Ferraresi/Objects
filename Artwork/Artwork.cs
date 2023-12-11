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

    public class Artwork
    {
        public string? Block { get; set; }
        public RectangleF Rectangle { get; set; } = new RectangleF();
        public PointF Location { get; set; } = new PointF();
        public bool LocationContinue { get; set; }
        public SizeF Size { get; set; } = new SizeF();
        public bool Scale { get; set; } = new bool();
        public RectangleF Crop { get; set; } = new RectangleF();
        public Color Color { get; set; } = new Color();
        public int Transparency { get; set; }
        public string? Font { get; set; }
        public Single Points { get; set; }
        public Single LineWidth { get; set; }
        public int Style { get; set; }
        public Point TAlign { get; set; }
        public Point BAlign { get; set; }
        public int HAlign { get; set; }
        public int VAlign { get; set; }
        public float CharSpacing { get; set; }
        public float LineSpacing { get; set; }
        public int Justification { get; set; }
        public string? Text { get; set; }
        public List<Objects.Claim> Texts { get; set; } = new List<Objects.Claim>();
        public string? Format { get; set; }
        public string? File { get; set; }
        public string? Field { get; set; }
        public Bitmap? Image { get; set; }
        public string? Logo { get; set; }
        public string Hyphen { get; set; } = "|";
        public List<PointF> Vertex { get; set; } = new List<PointF>();
        public bool Rotated { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public string? Group { get; set; }
        public string? Pantone { get; set; }
        public string? Name { get; set; }
        public string? Uri { get; set; }
        public string? Source { get; set; }
        public string? Caption { get; set; }
        public string? Header { get; set; }
        public bool Extend { get; set; }
        public string? Border { get; set; }
        public Dictionary<int, object> Columns { get; set; } = new Dictionary<int, object>();
        public Dictionary<int, object> Rows { get; set; } = new Dictionary<int, object>();
        public List<Artwork> Summary { get; set; } = new List<Artwork>();
        public string? xml { get; set; }
        public string? Json { get; set; }
    }
    public class Alignment
    {
        public int Left { get; set; }
        public int Center { get; set; }
        public int Right { get; set; }
    }

}



