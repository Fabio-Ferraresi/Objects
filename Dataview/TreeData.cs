using System.Text.Json.Nodes;
namespace Objects
{
    public class TreeData
    {
        public int Id { get; set; }
        public int? Root { get; set; }
        public int NodeId { get; set; }
        public int? ParentId { get; set; }
        public string? Name { get; set; }
        public bool HasChild { get; set; }
        public bool Expanded { get; set; }
        public bool IsSelected { get; set; }
        public JsonObject? Jobject { get; set; } = null;
        public List<int>? Children { get; set; } = null;
        public ViewControl? View { get; set; } = null;

    }
}