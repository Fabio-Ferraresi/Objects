namespace Objects
{
    public class Contract : Identity
    {
        public Employee? Employee { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public string? Type { get; set; }
        public decimal Salary { get; set; }
        public string? Duties { get; set; }
        public string? WorkShedule { get; set; }
        public string? PunchId { get; set; }
        public List<Job>? Job { get; set; }
        public Parent? Grade { get; set; }
        public Parent? Branch { get; set; }
        public Parent? Department { get; set; }
        public Parent? Country { get; set; }
        public List<Project>? Projects { get; set; }
        public List<Allowance>? Allowances { get; set; }

    }
}
