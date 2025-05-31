using System.ComponentModel.DataAnnotations;

namespace Objects
{
    public class Identity
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public Account? Account { get; set; }
        public String? StringId { get; set; }

    }
}