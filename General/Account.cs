namespace Objects
{
    public class Account:Identity
    {
        public int? DetailField { get; set; }
        public int? Collectionid { get; set; }
        public string? Format { get; set; }
        public string? Template { get; set; }
        public bool? ToDossier { get; set;}
        public string? Color { get; set; }
        public bool? isDeduction { get; set; }



    }
}