

namespace Objects
{
    public class FileTable:Identity
    {
        public string? FileId { get; set; }
        public bool isFolder { get; set; }
        public string? Extension { get; set; }
        public string? Path { get; set; }
        public string? Parent { get; set; }
    }
}
