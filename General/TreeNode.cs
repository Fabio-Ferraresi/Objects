namespace Objects
{
    public class TreeNode
    {
        public string? Id { get; set; } // Unique identifier for the node
        public string? ParentId { get; set; } // Parent node ID for hierarchy
        public string? Name { get; set; } // Display name of the node
        public bool Expanded { get; set; } // Indicates if the node is expanded
        public SubAssembly? Model { get; set; }
        public Part? Part { get; set; }// Model ID
        public List<TreeNode> Children { get; set; } = new(); // Child nodes
    }
}