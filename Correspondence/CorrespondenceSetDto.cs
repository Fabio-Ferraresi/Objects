
namespace Objects
{
    public class CorrespondenceSetDto
    {
        public int id { get; set; }
        public string? Name { get; set; }
        public Employee? employee { get; set; }
        public Account? Account { get; set; }
        public object? doc { get; set; }
        public DateTime? Date { get; set; }
        public int Collectionid { get; set; }
        public int Sender { get; set; }
        public int Recipient { get; set; }
        public string? Protocol { get; set; }
        public string? Subject { get; set; }
        public string? Reference { get; set; }
        public string? Filename { get; set; }
        public User? user { get; set; }
        public ContractSetDto? Contract { get; set; }
    }
}
