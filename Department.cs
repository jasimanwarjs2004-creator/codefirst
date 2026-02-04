using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign
{
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public string Manager { get; set; }
        public byte[] DepartmentEdit { get; set; } 

        
        public virtual ICollection<Employee> Employees { get; set; }
    }
    public class DepartmentValidator : AbstractValidator<Department>
    {
        public DepartmentValidator()
        {

            RuleFor(x => x.DeptName).Matches("^(Sales|Finance|HR)$").WithMessage("Department name must be either Sales, Finance, or HR.");

        }
    }

}



