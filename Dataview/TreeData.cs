using System.Text.Json.Nodes;
namespace Objects
{
    public class TreeData
    {
        public int Id { get; set; }
        public int NodeId { get; set; }
        public int? ParentId { get; set; }
        public string? stringid { get; set; }
        public int AccountId { get; set; }
        public string? Name { get; set; }
        public bool HasChildren { get; set; }
        public List<Group>? Children { get; set; }
        public bool Expanded { get; set; }
        public bool IsSelected { get; set; }
        public bool IsLeaf { get; set; }
        public Node SelectedNode { get; set; } = new();
        public Panel SelectedPanel { get; set; } = new();
        public Component SelectedComponent { get; set; } = new();
        public List<dynamic>? Records { get; set; }
    }
}