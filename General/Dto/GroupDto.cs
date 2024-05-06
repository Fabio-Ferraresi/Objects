namespace Objects
{
    public class GroupDto
    {
        public int? id { get; set; }
        public string? Stringid { get; set; }
        public string? Name { get; set; }
        public bool? isChild { get; set; }
        public int? Parentid { get; set; }
        public User? user { get; set; }

    }
}