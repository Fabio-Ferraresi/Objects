namespace Objects
{
    public class TreeNode
    {
        public string? Id { get; set; } // Unique identifier for the node
        public string? ParentId { get; set; } // Parent node ID for hierarchy
        public string? Name { get; set; } // Display name of the node
        public bool Expanded { get; set; } // Indicates if the node is expanded
        public Assembly? Model { get; set; }
        public Part? Part { get; set; }// Model ID
        public List<TreeNode> Children { get; set; } = new(); // Child nodes
    }

    public class FileItem
    {
        public int Id { get; set; }
        public string StreamId { get; set; }
        public string DirectoryPath { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public byte[] FileData { get; set; }
        public string Base64Data { get; set; }
        public bool IsFolder { get; set; }
        public List<FileItem> Children { get; set; } = new();
    }
}