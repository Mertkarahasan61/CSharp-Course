
using _31.ders_Inheritance__Hiding_Overriding_Sınıf;

class Program
{
    static void Main()
    {
        // nesne oluşturma create object
        Employee emp1 = new Employee(); // parent classdan nesne oluşturduk sadece parenttakilere erişebiliyoruz 
        emp1.EmpID= 101;
        emp1.EmpName = "Mert";
        emp1.Location = "Trabzon";
        System.Console.WriteLine("Employe Nesnesinin sonuçları:");
        System.Console.WriteLine(emp1.EmpID);
        System.Console.WriteLine(emp1.EmpName);
        System.Console.WriteLine(emp1.Location);
        System.Console.WriteLine();

        // nesne oluşturma create object Manager child için 
        Manager mgr1 = new Manager(); // parentin özelliklerine erişebiliyo   Manager, Employee class’ının üyelerini miras alıyor, ama emp1 nesnesinin içindeki değerleri miras almıyor.
        mgr1.EmpID = 102;    // değerleri tekrar yazmamız lazım farklı nesneler çünkü 
        mgr1.EmpName = "ali";
        mgr1.Location = "ankara";
        mgr1.DepartmentName = "ArdBilisim";

        System.Console.WriteLine("Manager Nesnesinin sonuçları:");
        System.Console.WriteLine(mgr1.EmpID);
        System.Console.WriteLine(mgr1.EmpName);
        System.Console.WriteLine(mgr1.Location);
        System.Console.WriteLine(mgr1.DepartmentName);
        System.Console.WriteLine(mgr1.GetTotalSalesOfTheYear());
        
        System.Console.WriteLine();

    


    SalesMan salesman1=new SalesMan();
    salesman1.EmpID = 103;    // değerleri tekrar yazmamız lazım farklı nesneler çünkü 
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
