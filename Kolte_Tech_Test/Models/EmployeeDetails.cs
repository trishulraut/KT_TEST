using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kolte_Tech_Test.Models
{
    public class VMSaveEmployeeDetails
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string DateofBrith { get; set; }
        public string ContactNo { get; set; }
       public List<VMExperience> EmpExperience { get; set; } 
    }

    public class VMExperience
    {
        public int ExperienceId { get; set; }
        public int EmployeeId { get; set; }
        public string CompanyName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public decimal YearofExperince { get; set; }
    }

    public class VMEmployee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string DateofBrith { get; set; }
        public string ContactNo { get; set; }


    }

}