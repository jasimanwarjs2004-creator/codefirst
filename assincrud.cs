using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign
{
    internal class assincrud
    {
        private readonly Model1 cfd = new Model1();
        /*public void ShowAll() 
        { var res = from e in cfd.Employees
                    select e; 
            foreach (var e in res) 
            { Console.WriteLine($"{e.EmpId} {e.EmpName} {e.DOB.ToShortDateString()} {e.DeptId} {e.Salary}"); } } */
     /*   public void AddNewEmployee()
        {
            try
            {
                Employee emp = new Employee { EmpId = "101", EmpName = "Ravi Kumar", DOB = DateTime.Parse("1995-03-15"), DeptId = 10, Salary = 45000 };
                cfd.Employees.Add(emp);
                int i = cfd.SaveChanges();
                Console.WriteLine($"{i} record(s) inserted.");
            }
            catch (Exception ex)

            {
                var res = cfd.GetValidationErrors();
                foreach (var item in res)
                {
                    if (item.ValidationErrors.Count > 0)
                    {
                        foreach (var err in item.ValidationErrors)
                        { Console.WriteLine(err.ErrorMessage); }
                    }
                }
            }
        }*/

        public void Testing()
        {
            try
            {
                Employee emp = new Employee
                {
                    EmpId = "E104",
                    EmpName = "jas",
                    DOB = DateTime.Parse("2004-07-07"),
                    DeptId = 20,
                    Salary = 70000
                };

                Department dept = new Department
                {
                    DeptId = 20,
                    DeptName = "HR"
                };

                var empValidator = new EmployeeValidator();
                var deptValidator = new DepartmentValidator();

                var empResult = empValidator.Validate(emp);
                var deptResult = deptValidator.Validate(dept);

                if (empResult.IsValid && deptResult.IsValid)
                {
                    cfd.Departments.Add(dept);
                    cfd.Employees.Add(emp);
                    cfd.SaveChanges();
                    Console.WriteLine("Employee and Department saved successfully!");
                }
                else
                {
                    foreach (var error in empResult.Errors)
                        Console.WriteLine("Employee Error: " + error.ErrorMessage);

                    foreach (var error in deptResult.Errors)
                        Console.WriteLine("Department Error: " + error.ErrorMessage);
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

        }
    }
}


    
