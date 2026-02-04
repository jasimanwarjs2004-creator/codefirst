using assign;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*assincrud demo = new assincrud();
            demo.Testing();*/
           
                using (var context = new Model1())
                {
                    var employees = context.Employees.ToList();

                    foreach (var emp in employees)
                    {
                        Console.WriteLine(
                            $"EmpId: {emp.EmpId}, Name: {emp.EmpName}, Salary: {emp.Salary}, Bonus Salary: {emp.BonusSalary()}"
                        );
                    }
                }
            }
        }

}
/*
using System;
using assign;

class Program
{
    static void Main(string[] args)
    {
        bool continueLoop = true;

        while (continueLoop)
        {
            using (var cfd = new Model1())
            {
                // Accept Department details
                Console.WriteLine("Enter Department Id:");
                int deptId = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Department Name (Sales/Finance/HR):");
                string deptName = Console.ReadLine();

                Console.WriteLine("Enter Manager Name:");
                string manager = Console.ReadLine();

                Department dept = new Department
                {
                    DeptId = deptId,
                    DeptName = deptName,
                    Manager = manager
                };

                // Accept Employee details
                Console.WriteLine("Enter Employee Id (e.g., E101):");
                string empId = Console.ReadLine();

                Console.WriteLine("Enter Employee Name:");
                string empName = Console.ReadLine();

                Console.WriteLine("Enter Salary:");
                int salary = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter Date of Birth (yyyy-MM-dd):");
                DateTime dob = DateTime.Parse(Console.ReadLine());

                Employee emp = new Employee
                {
                    EmpId = empId,
                    EmpName = empName,
                    DeptId = deptId, 
                    Salary = salary,
                    DOB = dob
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

           
            Console.WriteLine("Do you want to continue? (y/n)");
            string choice = Console.ReadLine();
            if (choice.ToLower() != "y")
            {
                continueLoop = false;
            }
        }

        Console.WriteLine("Program ended.");
    }
}*/

 