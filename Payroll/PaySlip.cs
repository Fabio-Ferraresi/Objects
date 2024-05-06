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
        public List<Contract>? Contracts { get; set; }
        public Punctuality? Punctuality { get; set; }=  new Punctuality();
        public decimal SalaryperMinute { get; set; }
        public List<DateTime>? WorkSchedule { get; set; }
        public Attendance? Attendance { get; set; }
        public PayData? Paydata { get; set; }
        public Summary? Summary { get; set; }
        public User? user { get; set; }

    }

    public class PayData 

    { 
        public Earnings? Earnings { get; set; }  = new Earnings();
        public Deductions? Deductions { get; set; }=new Deductions();
        public Decimal? NetPay { get; set; }
    }

    public class Earnings 
    { 
        public List<PayslipItem>? Salary { get; set; }  = new List<PayslipItem>();
        public List<PayslipItem>? Overtime { get; set; } = new List<PayslipItem>();
        public List<PayslipItem>? Welfare { get; set; }= new List<PayslipItem>();
        public List<PayslipItem>? Additions { get; set; } = new List<PayslipItem>();
    }

    public class Deductions
    {
        public List<PayslipItem>? Contributions { get; set; } = new List<PayslipItem>();
        public List<PayslipItem>? Repayments { get; set; } = new List<PayslipItem>();
        public List<PayslipItem>? Liabilities { get; set; } = new List<PayslipItem>();
    }

    public class Summary
    {
        public decimal Earnings { get; set; } 
        public EarningSummary? EarningSummary { get; set; } = new EarningSummary();
        public decimal Taxable { get; set; }
        public List<TaxableDetail>? TaxableDetails { get; set; }= new List<TaxableDetail>();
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
}
