using Objects;

namespace Objects
{
    public class Group
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public List<Group>? Children { get; set; }
        public String? StringId { get; set; }
        public int Order { get; set; }
        public bool isGroup { get; set; }
        public bool LoadChildren { get; set; }
    }
}
