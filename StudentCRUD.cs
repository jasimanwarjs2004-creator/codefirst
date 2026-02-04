using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace codefirst
{
    
    internal class StudentCRUD
    {
        cfapproach cfd = new cfapproach();
        /* public void showAll()
         {
             var res = from t in cfd.Students
                       select t;
             foreach(var t in res)
             {
                 Console.WriteLine($"{t.studentid}       {t.studentname}     {t.DOB}     {t.phone}     {t.address}");
             }
         }*/
        public void AddNewStudent()
        {
            try
            {
                student s = new student();
                s.studentid = 100;
                s.studentname = "Jasim";
                s.DOB = DateTime.Parse("07-07-2004");
                s.address = "kanyakumari";
                s.phone = "9997676";

                cfd.students.Add(s);   // <-- add the entity to the DbSet
                int i = cfd.SaveChanges();  // commit changes to database
                Console.WriteLine(i);
            }
            catch (Exception ex)
            {
                var res=cfd.GetValidationErrors();  //read validation errors
                foreach(var item in res)
                {
                    if(item.ValidationErrors.Count>0)
                    {
                        foreach(var err in item.ValidationErrors)
                        {
                            Console.WriteLine(err.ErrorMessage);
                        }
                    }
                }
            }
        }
        public void testing()
        {
            try
            {
                student s = new student();
                s.studentid = 100;
                s.studentname = "Jasim";
                s.DOB = DateTime.Parse("07-07-2036");
                s.address = "kanyakumari";
                s.phone = "9997676ade";
                var validator = new studentvalidator();
                var result=validator.Validate(s);
                cfd.students.Add (s);
                Console.WriteLine(result.IsValid);
                if(!result.IsValid)
                {
                    throw new Exception(result.Errors.First().ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                
            }

        }
        /*public void AddNewStudent2()
        {
            student s = new student();
            s.studentid = 200;
            s.studentname = "Vimal";
            s.DOB = DateTime.Parse("2004-11-27");
            s.address = "vilupuram";
            s.phone = "999899011";

            cfd.students.Add(s);   // <-- add the entity to the DbSet
            int i = cfd.SaveChanges();  // commit changes to database
            Console.WriteLine(i);
        }*/

    }
}
