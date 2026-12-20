using _30.ders_Properties_and_Indexers_Sınıf;

namespace  _30.ders_Properties_Indexers_ana
{
    public class Program3
    {
        static void Main()
        {  
            Employee3 emp1 = new Employee3(); // nesne oluşturduk 

            emp1.EmpId = 101;  // EmpId propertisine geldik değer atadık seti sayesinde
            emp1.EmpName = "MERT";  
            emp1.Job = "bİLGİSAYAR";
            Employee3.CompanyName = "ABC Şirketi";  // Static property’e nesne üzerinden değil class adı üzerinden değer atarsın.

            System.Console.WriteLine(Employee3.CompanyName);
            System.Console.WriteLine(emp1.EmpId);  // getle de çıkardık 
            System.Console.WriteLine(emp1.EmpName);
            System.Console.WriteLine(emp1.Job);


           

            










        }
    }
}
