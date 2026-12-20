
using _32.ders_Abstract_Classes_And_Interfaces_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_main
{
    class Program5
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

            // Iemployee2   Ipersondan mirasa almıştı 
            IEmployee2 emp;
            emp = new Manager5(106,"aaaa","bbbb","cccc");
            System.Console.WriteLine(emp.DateOfBirth);  // artık Iemployee Ipersonun içinde olan şeyleride kullanabiliyo  ama hala sadece managere ait şeylere erişemiyo
            System.Console.WriteLine(emp.GetAge());  // özetle child parentin özelliklerine erişebiliyo  o yüzden Iemployee Ipersonun yapabildiklerini yapıyo artık
                                                    // Iemployee2 managerde kendisiyle ortak olanlara erişebiliyo managerin kendi özelliklerine erişemez Iemployeenin kendisinin sahip olduklarına managerde sahip olduğundan öyle erişebiliyo



            // Iperson    // ama Iperson sadece kendininkileri kullanabiliyo manager de çünkü Employeden miras almıyo 
            Iperson2 person;  
            person = new Manager5(105, "a", "b", "c");  
            System.Console.WriteLine(person.DateOfBirth);  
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

