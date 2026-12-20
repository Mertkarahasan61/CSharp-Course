using _31.ders_Inheritance__Hiding_Overriding_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_ana
{
    class Program2
    {
        static void Main()
        {

            Employee1 emp1 = new Employee1(101,"Scott","Hyberadd");  // constructor ile ilk değeri atadık burda base yoktu
            
            System.Console.WriteLine("Employe Nesnesinin sonuçları:");  
            System.Console.WriteLine(emp1.EmpID);
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Location);
            System.Console.WriteLine();


            Manager2 mgr1 = new Manager2(102,"Allen","New York","Accounting");  // bunda base de vardı child constructorın gövdesine girmeden önce parent constructore gider ve gövdeye girer bu değerler eşlenir sonrasında child constructor gövdesi çalışır 
            

            System.Console.WriteLine("Manager Nesnesinin sonuçları:");
            System.Console.WriteLine(mgr1.EmpID);   // bunlar properties get kısmıydı return _empıd vardı empıdyi constructordan elde ettik  burda da yazdırdık
            System.Console.WriteLine(mgr1.EmpName);
            System.Console.WriteLine(mgr1.Location);
            System.Console.WriteLine(mgr1.DepartmentName);
            System.Console.WriteLine(mgr1.GetTotalSalesOfTheYear());
            System.Console.WriteLine();            




            SalesMan2 salesman1 = new SalesMan2(103,"ahmet","izmir","ege");
           

            System.Console.WriteLine("Salesman Nesnesinin sonuçları:");
            System.Console.WriteLine(salesman1.EmpID);
            System.Console.WriteLine(salesman1.EmpName);
            System.Console.WriteLine(salesman1.Location);
            System.Console.WriteLine(salesman1.Region);
            System.Console.WriteLine(salesman1.GetSalesOfTheCurrentMonth());
            
        }
    }
}
