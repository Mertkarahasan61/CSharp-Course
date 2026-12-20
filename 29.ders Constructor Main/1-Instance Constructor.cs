using _29.ders_Constructor;

namespace _29.ders_Constructor_Main
{
    public class Program
    {
        static void Main()
        {   // 3 tane nesne oluşturduk
            Employee emp1 = new Employee(101, "Mert", "Bilgisayar Mühendisi");   // nesne oluşturken sınıfa erişiyoruz aynı zamanda otomatik constructorada erişiyoruz 
            Employee emp2 = new Employee(102,"Berkay","Gastronomi");
            Employee emp3 = new Employee(103,"Mustafa","Merkez");

            
            // fieldsleri göster
            System.Console.WriteLine("1.ci nesne");
            System.Console.WriteLine(emp1.empID);
            System.Console.WriteLine(emp1.empName);
            System.Console.WriteLine(emp1.job);
            System.Console.WriteLine(" ");

            System.Console.WriteLine("2.ci nesne");
            System.Console.WriteLine(emp2.empID);
            System.Console.WriteLine(emp2.empName);
            System.Console.WriteLine(emp2.job);
            System.Console.WriteLine(" ");


            System.Console.WriteLine("3.ci nesne");
            System.Console.WriteLine(emp3.empID);
            System.Console.WriteLine(emp3.empName);
            System.Console.WriteLine(emp3.job);










        }
    }
}