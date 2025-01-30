
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Payroll: Identity
    {
        public Company? Company { get; set; }
        public List<Employee>? Employees { get; set; }
        public DateTime Date { get; set; }
        public Period? Period { get; set; }
        public List<PaySlip>? PaySlips { get; set; }
        public List<PayrollItem>? PayrollItems { get; set; }
    }
    public class PayrollItem : Identity
    {
        public Employee? Employee { get; set; }
        public List<PayRollItemData>? PayRollItemData { get; set; }
        public PaySlip? PaySlip { get; set; }
    }
    public class PayRollItemData
    {
        public decimal BasicSalary { get; set; }
        public decimal Taxable { get; set; }
        public decimal NonTaxable { get; set; }
        public decimal TaxableAdditions { get; set; }
        public decimal NonTaxableAdditions { get; set; }
        public decimal SalaryTax { get; set; }
        public decimal PEmployee { get; set; }
        public decimal PEmployer { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }

    }

}
