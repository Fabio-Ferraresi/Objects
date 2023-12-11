namespace Objects
{
    public class GroupDto
    {
        public string? Name { get; set; }
        public bool? isChild { get; set; }
        public int? Parentid { get; set; }
        public User? user { get; set; }

    }
}