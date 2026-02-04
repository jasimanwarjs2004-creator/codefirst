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
    [Table("employeetable")]
    public class Employee
    {
        /*[Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Column("Eid")]
        public int EmpId { get; set; }

        [Column("empname", TypeName = "varchar")]
        [MaxLength(25)]
        [Required]
        public string EmpName { get; set; }

        [Column("DeptId", TypeName = "int")]
        public int DeptId { get; set; }

        [Column("salary", TypeName = "int")]
        public int Salary { get; set; }

        [Column("dateOfBirth", TypeName = "date")]
        public DateTime DOB { get; set; }*/
       
        public string EmpId { get; set; }

   
        public string EmpName { get; set; }

        public int DeptId { get; set; }

       
        public int Salary { get; set; }

      
        public DateTime DOB { get; set; }
        public virtual Department Department { get; set; }
    }
        public class EmployeeValidator : AbstractValidator<Employee>
        {
            public EmployeeValidator()
            {
            RuleFor(x => x.EmpId).Matches(@"^E\d{3}$").WithMessage("EmpId must start with 'E' followed by exactly 3 digits.");
            RuleFor(x => x.EmpName).NotEmpty().Length(2, 25);
            RuleFor(x => x.Salary).LessThan(150000).GreaterThan(50000);
            RuleFor(x => x.DOB).LessThan(DateTime.Today);
                
            }
        }
    }


