using _31.ders_Inheritance__Hiding_Overriding_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_ana
{
    class Program3
    {
        static void Main()
        {

            Employee2 emp1 = new Employee2(101, "Scott", "Hyberadd");  

            System.Console.WriteLine("Employe Nesnesinin sonuçları:");
            System.Console.WriteLine(emp1.EmpID);
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Location);
            System.Console.WriteLine(emp1.GetHealthInsuranceAmount());  // bunda employeeninki mantıken 
            System.Console.WriteLine();
            
            Employee2 emp2 = new Manager3(103, "An", "w York", "sss");  // bunu Employee2 emp2 =mgr1 diyede yazabilirdi  // Method hiding’de C# hangi methoda bakacağını referans tipine göre belirler. Employee2 referans tipi Manager3 nesne
            System.Console.WriteLine(emp2.GetHealthInsuranceAmount());  // employeeninki çıkar 
            System.Console.WriteLine();
            // Method hiding’de hangi methodun çalışacağı nesnenin gerçek tipinden çok referans tipine bağlıdır. new parent methodunu silmez, child tarafında gizler

            Manager3 mgr1 = new Manager3(102, "Allen", "New York", "Accounting"); 

            System.Console.WriteLine("Manager Nesnesinin sonuçları:");
            System.Console.WriteLine(mgr1.EmpID);   
            System.Console.WriteLine(mgr1.EmpName);
            System.Console.WriteLine(mgr1.Location);
            System.Console.WriteLine(mgr1.DepartmentName);
            System.Console.WriteLine(mgr1.GetTotalSalesOfTheYear());
            System.Console.WriteLine(mgr1.GetHealthInsuranceAmount());// şimdi ekledik  Managerinki çıktı
            System.Console.WriteLine();

            // newin asıl amacı C#’a şunu açıkça söylemek: “Evet, parent’taki aynı isimli methodu biliyorum ve bunu bilerek gizliyorum.”


            SalesMan2 salesman1 = new SalesMan2(103, "ahmet", "izmir", "ege");


            System.Console.WriteLine("Salesman Nesnesinin sonuçları:");
            System.Console.WriteLine(salesman1.EmpID);
            System.Console.WriteLine(salesman1.EmpName);
            System.Console.WriteLine(salesman1.Location);
            System.Console.WriteLine(salesman1.Region);
            System.Console.WriteLine(salesman1.GetSalesOfTheCurrentMonth());
            

        }
    }
}
