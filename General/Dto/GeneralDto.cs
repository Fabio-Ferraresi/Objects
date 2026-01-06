
namespace Objects
{
    public class GeneralDto
    {
        public int id { get; set; }
        public int parentid { get; set; }
        public int Accountid { get; set; }
        public string? StringId { get; set; }
        public int Info { get; set; }
        public string? Collection { get; set; }
        public string? Format { get; set; }
        public FileItem? FileItem { get; set; }
        public User? User { get; set; }
        public int Redis { get; set; }
    }

}

