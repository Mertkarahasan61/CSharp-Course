using _29.ders_Constructor;

namespace _29.ders_Constructor_Main
{
    public class Program2
    {
        static void Main()
        {   // 3 tane nesne oluşturduk
            Employee2 emp1 = new Employee2(101, "Mert", "Bilgisayar Mühendisi");
            Employee2 emp2 = new Employee2(102, "Berkay", "Gastronomi");
            Employee2 emp3 = new Employee2(103, "Mustafa", "Merkez");
            Employee2 emp4 = new Employee2();  // farklı constructoru tercih ettik ID degeri var diger degerleri null dur
            emp4.empName = "İsim";  // geri kalanı böle atadık
            emp4.job = "Meslek";
            // fieldsleri göster
            System.Console.WriteLine(emp4.empID); // 1 cikar
            System.Console.WriteLine(Employee1.companyName); 
            System.Console.WriteLine("1.ci nesne");
            System.Console.WriteLine(emp1.empID);
            System.Console.WriteLine(emp1.empName);
            System.Console.WriteLine(emp1.job);
            System.Console.WriteLine(" ");

            System.Console.WriteLine(Employee1.companyName);
            System.Console.WriteLine("2.ci nesne");
            System.Console.WriteLine(emp2.empID);
            System.Console.WriteLine(emp2.empName);
            System.Console.WriteLine(emp2.job);
            System.Console.WriteLine(" ");

            System.Console.WriteLine(Employee1.companyName);
            System.Console.WriteLine("3.ci nesne");
            System.Console.WriteLine(emp3.empID);
            System.Console.WriteLine(emp3.empName);
            System.Console.WriteLine(emp3.job);










        }
    }
}