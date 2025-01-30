using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class PaySlip : Identity
    {
        public Employee? Employee { get; set; }
        public Period? Period { get; set; }
        public Attendance? Attendance { get; set; }
        public PayData? Paydata { get; set; }
        public Summary? Summary { get; set; }
        public List<Settings>? Settings { get; set; }
        public User? user { get; set; }

    }

    public class PayData 

    {
        public Dictionary<string, List<PayslipItem>> Earning { get; set; } = new Dictionary<string, List<PayslipItem>>();
        public Dictionary<string, List<PayslipItem>> Deduction { get; set; } = new Dictionary<string,List<PayslipItem>>();
        public Decimal? NetPay { get; set; }
    }


   public class Summary
    {
        public decimal BasicSalary { get; set; }
        public decimal Taxable { get; set; }
        public decimal SalaryTax { get; set; }
        public decimal PEmployee { get; set; }
        public decimal PEmployer { get; set; }
        public decimal Earnings { get; set; } 
        public decimal Additions { get; set; }
        public decimal Contributions { get; set; }
        public decimal Deductions { get; set; }
        public decimal Repayments { get; set; }
        public decimal Liabilities { get; set; }
        public decimal NetPay { get; set; }
    }

    public class EarningSummary
    {
        public decimal Earnings { get; set; }
        public decimal Overtime { get; set; }
        public decimal Welfare { get; set; }
        public decimal Additions { get; set; }
    }

    public class TaxableDetail
    {
        public String? Name { get; set; }
        public decimal Value { get; set; }

    }

    public class PayslipItem
    {
        public string? Stringid { get; set; }
        public string? Name { get; set; }
        public string? Group { get; set; }
        public string? Base { get; set; }
        public string? Value { get; set; }
        public decimal Rate { get; set; }
        public string? Payee { get; set; }
        public decimal Amount { get; set; }
        public bool Taxable { get; set; }
        public string? Applicable { get; set; }
        public Period? Period { get; set; }  
        public List<PayslipItem>? Slabs { get; set; }

    }

    public class Settings
    {
        public string? Name { get; set; }
        public Dictionary<string,string>? Values { get; set; }
        public string? xml { get; set; }

    }
}
