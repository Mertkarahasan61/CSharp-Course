using System;
using System.Collections.Generic;
using System.Text;

using _30.ders_Properties_and_Indexers_Sınıf;

namespace _30.ders_Properties_Indexers_ana
{
    public class Program5
    {
        static void Main()
        {
            Employee5 emp1 = new Employee5(); 

            emp1.EmpId = 101;
            emp1.EmpName = "MERT";
            emp1.Job = "bİLGİSAYAR";
            Employee4.CompanyName = "ABC Şirketi";
            emp1.Tax = 50;
            emp1.NativePlace = "Merhaba"; // auto propertiesde normal propertiyle aynı geti de setide var burda seti kullandık
            emp1.NativePlace2 = "AAAAAAA";
            // System.Console.WriteLine(emp1.NativePlace2); bu çalışmaz internal çünkü get 

            System.Console.WriteLine(emp1.NativePlace);  // burda da get methodu kullanıldı
            
            System.Console.WriteLine(Employee5.CompanyName);
            System.Console.WriteLine(emp1.EmpId);
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Job);
            System.Console.WriteLine(emp1.Salary); 
            System.Console.WriteLine(emp1.CalculateNetSalary()); 















        }
    }
}
