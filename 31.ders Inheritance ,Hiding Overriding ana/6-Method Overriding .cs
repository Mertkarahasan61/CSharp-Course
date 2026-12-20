using _31.ders_Inheritance__Hiding_Overriding_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_ana
{
    class Program4
    {
        static void Main()
        {

            Employee3 emp1 = new Employee3(101, "Scott", "Hyberadd");

            System.Console.WriteLine("Employe Nesnesinin sonuçları:");
            System.Console.WriteLine(emp1.EmpID);
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Location);                
            System.Console.WriteLine(emp1.GetHealthInsuranceAmount());   // employenin methodu çıkıyo ve employenin değeri çıkıyo 500 çünkü nesnenin tipi önemli
            System.Console.WriteLine();

            Employee3 emp2 = new Manager4(103, "An", "w York", "sss");  // overriding’de C#  referans tipine bakmaz. Gerçekte oluşturulan nesnenin tipine bakar.
            System.Console.WriteLine(emp2.GetHealthInsuranceAmount());   // nesnenin tipi Manager4 bu yüzden childde çalışcak 
                                                                          // childde base de vardı o yüzden önce parentteki çalışcak sonra childdeki 
            System.Console.WriteLine();
            

            Manager4 mgr1 = new Manager4(102, "Allen", "New York", "Accounting");

            System.Console.WriteLine("Manager Nesnesinin sonuçları:");
            System.Console.WriteLine(mgr1.EmpID);
            System.Console.WriteLine(mgr1.EmpName);
            System.Console.WriteLine(mgr1.Location);
            System.Console.WriteLine(mgr1.DepartmentName);
            System.Console.WriteLine(mgr1.GetTotalSalesOfTheYear());
            System.Console.WriteLine(mgr1.GetHealthInsuranceAmount());  //  nesnenin tipi manager o yüzden childin methodu çalışcak
            System.Console.WriteLine();

           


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
