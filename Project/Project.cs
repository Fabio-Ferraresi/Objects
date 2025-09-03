using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Project:Identity
    {
        public Company? Stakeholder { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal? Quota { get; set; }
    }
    public class TaskData
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskName { get; set; }
        public Company? Stakeholder { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration { get; set; }
        public int? ParentId { get; set; }
        public int Completed { get; set; }
        public int Planned { get; set; }
        public int Balance { get; set; }
        public int ActualDays { get; set; }
        public int ActualAccrued { get; set; }
    }

}
