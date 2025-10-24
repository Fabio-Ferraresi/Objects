using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Period
    {
        public int id { get; set; }
        public Account? Account { get; set; }
        public string? Name { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public int serial { get; set; }
        public List<Period>? SubPeriods { get; set; }
        public List<PeriodData>? Payslips { get; set; }

        /// <summary>
        /// Returns true if this period is fully within <paramref name="other"/>.
        /// Null start means unbounded past; null end means unbounded future.
        /// </summary>
        public bool IsWithin(Period? other)
        {
            if (other == null) return false;

            var s1 = DateStart ?? DateTime.MinValue;
            var e1 = DateEnd ?? DateTime.MaxValue;
            var s2 = other.DateStart ?? DateTime.MinValue;
            var e2 = other.DateEnd ?? DateTime.MaxValue;

            return s1 >= s2 && e1 <= e2;
        }

        /// <summary>
        /// Static helper: returns true if p1 is fully within p2.
        /// </summary>
        public static bool IsWithin(Period? p1, Period? p2)
        {
            if (p1 == null || p2 == null) return false;
            return p1.IsWithin(p2);
        }
    }

    public class PeriodData
    {
        public int id { get; set; }
        public Period? Period { get; set; }
        public string? xml { get; set; }
    }

}
