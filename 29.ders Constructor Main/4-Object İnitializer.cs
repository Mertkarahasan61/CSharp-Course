using _29.ders_Constructor;

namespace _29.ders_Constructor_Main
{
    public class Program3
    {
        static void Main()
        {   
            Employee3 emp1 = new Employee3(101, "Mert", "Bilgisayar Mühendisi");
            Employee3 emp2 = new Employee3(102, "Berkay", "Gastronomi");
            Employee3 emp3 = new Employee3(103, "Mustafa", "Merkez");
            Employee3 emp4 = new Employee3() //  constructor çalışır sonra nesne oluşur sonra field'a değer atanır sırayla alttaki parantezli yer de dahil yaptıklarımız 
            // Constructor parametreleri constructor’a gider. Object initializer ise nesne oluşturulduktan sonra field/property değerlerini doğrudan classdaki parametrelere atar.
            {

                empName = "İsim" ,  // bolede yazabiliriz parantez içinde buna Object initializer denir 
                                    // araya , koy ve ; sona bide emp4. demedik bunun özelliğide böle farklı constructor kullanımı bu
                job = "Meslek"
            };
            
            
            System.Console.WriteLine(emp4.empID); 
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