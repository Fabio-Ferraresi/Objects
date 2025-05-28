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

    public class SetDataItem
    {
        public string? StringId { get; set; }
        public int Object { get; set; }
        public int Field { get; set; }
        public string? FieldName { get; set; }
        public object? Value { get; set; }
        public byte[]? BValue { get; set; }
        public bool Unique { get; set; } = true;
    }
    public class SetData
    {
        public bool isNew { get; set; }
        public string? Collection { get; set; }
        public int Match { get; set; }
        public List<SetDataItem>? items { get; set; }
        public User? user { get; set; }
    }



}
