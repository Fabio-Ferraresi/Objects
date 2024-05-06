using Objects;

namespace Objects
{
    public class XmlUploadDto
    {

        public int id { get; set; }
        public int Field { get; set; }
        public string? Filename { get; set; }
        public User? user { get; set; }
    }
}
