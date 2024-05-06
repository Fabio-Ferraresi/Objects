using Microsoft.AspNetCore.Http;

namespace Objects
{
    public class SaveDto
    {

        public int Object { get; set; }
        public int Field { get; set; }
        public string? Value { get; set; }
        public bool? Unique { get; set; }
        public string? Table { get; set; }
        public byte[]? BValue { get; set; }
        public IFormFile? File { get; set; }
        public User? user { get; set; }
    }
}
