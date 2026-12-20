using _31.ders_Inheritance__Hiding_Overriding_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_ana
{
    class Program1
    {
        static void Main()
        {
            
            Employee emp1 = new Employee(); 
            emp1.EmpID = 101;
            emp1.EmpName = "Mert";
            emp1.Location = "Trabzon";
            System.Console.WriteLine("Employe Nesnesinin sonuçları:");
            System.Console.WriteLine(emp1.EmpID);
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Location);
            System.Console.WriteLine();

            
            Manager1 mgr1 = new Manager1();
            mgr1.EmpID = 102;     
            mgr1.EmpName = "ali";
            mgr1.Location = "ankara";
            mgr1.DepartmentName = "ArdBilisim";

            System.Console.WriteLine("Manager Nesnesinin sonuçları:");
            System.Console.WriteLine(mgr1.EmpID);
            System.Console.WriteLine(mgr1.EmpName);
            System.Console.WriteLine(mgr1.Location);
            System.Console.WriteLine(mgr1.DepartmentName);
            System.Console.WriteLine(mgr1.GetTotalSalesOfTheYear());
            System.Console.WriteLine(mgr1.GetFullDepartmentName());  // bu nesnenin değerlerini vericek base dedik diye parentin değerini vercek diye bir şey yok değer başka muhabbet
            System.Console.WriteLine();             // base, başka bir parent nesnesinin değerlerine ulaşmaz. İçinde bulunduğumuz child nesnenin, parent class'tan gelen kısmına erişir.




            SalesMan salesman1 = new SalesMan();
            salesman1.EmpID = 103;    
            salesman1.EmpName = "ahmet";
            salesman1.Location = "izmir";
            salesman1.Region = "ege";

            System.Console.WriteLine("Salesman Nesnesinin sonuçları:");
            System.Console.WriteLine(salesman1.EmpID);
            System.Console.WriteLine(salesman1.EmpName);
            System.Console.WriteLine(salesman1.Location);
            System.Console.WriteLine(salesman1.Region);
            System.Console.WriteLine(salesman1.GetSalesOfTheCurrentMonth());
            System.Console.WriteLine();
        }
    }
}
