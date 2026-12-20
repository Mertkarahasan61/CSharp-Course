using System;
using System.Collections.Generic;
using System.Text;

using _30.ders_Properties_and_Indexers_Sınıf;

namespace _30.ders_Properties_Indexers_ana
{
    public class Program4
    {
        static void Main()
        {
            Employee4 emp1 = new Employee4();  // constructor direkt çalıştı değeri atadı 

            emp1.EmpId = 101;  
            emp1.EmpName = "MERT";
            emp1.Job = "bİLGİSAYAR";
            Employee4.CompanyName = "ABC Şirketi";
            emp1.Tax = 50;  // tax propertisiyle  50 değeri atadık set sayesinde ama get yok yazdıramicaz

            System.Console.WriteLine(Employee4.CompanyName);
            System.Console.WriteLine(emp1.EmpId);  
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Job);
            System.Console.WriteLine(emp1.Salary); // get ile de propertiesden gösterdik 
            System.Console.WriteLine(emp1.CalculateNetSalary()); // methodu çağırdık















        }
    }
}
