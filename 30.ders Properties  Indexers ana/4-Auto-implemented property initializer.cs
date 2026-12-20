using System;
using System.Collections.Generic;
using System.Text;

using _30.ders_Properties_and_Indexers_Sınıf;

namespace _30.ders_Properties_Indexers_ana
{
    public class Program6
    {
        static void Main()
        {
            Employee6 emp1 = new Employee6();

            emp1.EmpId = 101;
            emp1.EmpName = "MERT";
            emp1.Job = "bİLGİSAYAR";
            Employee6.CompanyName = "ABC Şirketi";
            emp1.Tax = 50;
            emp1.NativePlace = "Merhaba"; 
          

            System.Console.WriteLine(emp1.NativePlace2);  // ilk atadığımız değer çıkcak


            System.Console.WriteLine(emp1.NativePlace);  
            
            System.Console.WriteLine(Employee6.CompanyName);
            System.Console.WriteLine(emp1.EmpId);
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Job);
            System.Console.WriteLine(emp1.Salary);
            System.Console.WriteLine(emp1.CalculateNetSalary());















        }
    }
}
