
using _32.ders_Abstract_Classes_And_Interfaces_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_main
{
    class Program4
    {
        static void Main()
        {

            //   Employee emp1 = new Employee(101, "Scott", "Hyberadd");  // abstracts olduğu için nesne oluşturamıyoruz

            /*  System.Console.WriteLine("Employe Nesnesinin sonuçları:");
              System.Console.WriteLine(emp1.EmpID);
              System.Console.WriteLine(emp1.EmpName);
              System.Console.WriteLine(emp1.Location);
              System.Console.WriteLine(emp1.GetHealthInsuranceAmount());  
              System.Console.WriteLine();  */

            // Iperson
            Iperson person;  // şimdi ekledik 
            person = new Manager4(105, "a", "b", "c");  // şimdi ekledik  personun bakış acısından Manager4 nesnesi oluşturduk
            System.Console.WriteLine(person.DateOfBirth);  // yani sadece persondan implement edilenler gösteriliyo managere özel şeylere veya managerin başkasından implement ettiği şeyleri göremiyoruz yazamayız
            System.Console.WriteLine(person.GetAge());



            Employee3 emp2 = new Manager3(103, "An", "w York", "sss");
            System.Console.WriteLine(emp2.GetHealthInsuranceAmount());    
            
            emp2 = new SalesMan3(104, "mehmet", "antalyair", "mars");  
            System.Console.WriteLine(emp2.GetHealthInsuranceAmount());
            System.Console.WriteLine();
            

            Manager mgr1 = new Manager(102, "Allen", "New York", "Accounting");

            System.Console.WriteLine("Manager Nesnesinin sonuçları:");
            System.Console.WriteLine(mgr1.EmpID);
            System.Console.WriteLine(mgr1.EmpName);
            System.Console.WriteLine(mgr1.Location);
            System.Console.WriteLine(mgr1.DepartmentName);
            System.Console.WriteLine(mgr1.GetTotalSalesOfTheYear());
            System.Console.WriteLine(mgr1.GetHealthInsuranceAmount());
            System.Console.WriteLine();




            SalesMan salesman1 = new SalesMan(103, "ahmet", "izmir", "ege");


            System.Console.WriteLine("Salesman Nesnesinin sonuçları:");
            System.Console.WriteLine(salesman1.EmpID);
            System.Console.WriteLine(salesman1.EmpName);
            System.Console.WriteLine(salesman1.Location);
            System.Console.WriteLine(salesman1.Region);
            System.Console.WriteLine(salesman1.GetSalesOfTheCurrentMonth());
            System.Console.WriteLine(salesman1.GetHealthInsuranceAmount());


        }
    }
}

