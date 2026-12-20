using _29.ders_Constructor;

namespace _29.ders_Constructor_Main
{
    public class Program1
    {
        static void Main()
        {   // 3 tane nesne oluşturduk
            Employee1 emp1 = new Employee1(101, "Mert", "Bilgisayar Mühendisi");  
            Employee1 emp2 = new Employee1(102, "Berkay", "Gastronomi");
            Employee1 emp3 = new Employee1(103, "Mustafa", "Merkez");


            // fieldsleri göster
            System.Console.WriteLine(Employee1.companyName);  // static companyNameyi çağırdık classtan çağırdık tüm nesneler için ortak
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