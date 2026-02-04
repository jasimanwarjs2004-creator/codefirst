using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign
{
    public static class ClassExtension
    {
        
            public static decimal BonusSalary(this Employee emp)
            {
                return emp.Salary * 0.30m;
            }
        }
    }


