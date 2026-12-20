namespace _29.ders_Constructor
{
    public class Employee1
    {
        // fields
        public int empID;
        public string empName;

        public string job;
        public static string companyName;

        //Instance constructor
        public Employee1(int empID, string empName, string job)   
        {
            this.empID = empID;  
            this.empName = empName;
            this.job = job;
        }


        // static constructor                 // Static constructor, class ilk kez kullanılacağı zaman otomatik çalışan ve sadece 1 kere çalışan constructor’dır.     
        // Instance constructor olsaydı: 3 nesne oluşturduğun için 3 kere çalışırdı. Ama: sadece 1 kere çalışır.
        static Employee1(){    
            companyName = "ABC Industruyel";  // Buradaki:  companyName  tek bir nesneye ait değil.  emp1'in companyName'i  emp2'nin companyName'i  diye ayrı ayrı yok.  Class’a ait ortak değer:  Employee.companyName 
        }
    }
}



/*     Static constructor’ın önemli kuralları
 *     
 *     static olmak zorunda.
 *     Class adıyla aynı adı taşır.
 *     Parametre alamaz.
 *     public, private gibi access modifier yazılmaz.
 *     Elle çağrılamaz.
 *     Otomatik çalışır.
 *     Sadece bir kere çalışır.
 *     Static constructor'ı kimse doğrudan çağırmaz. .NET kendisi çağırır.
 *     Bu yüzden: public static Employee()  // ❌
                            private static Employee() // ❌ gibi erişim belirleyicilerin bir anlamı olmaz.
 *     
 *         bu arada Normal constructor şu şekilde çağrılır: Employee emp1 = new Employee();  Buradaki:  new Employee()  constructor’ı tetikler.   
 *        Ama static constructor için böyle özel bir çağrı yapamazsın; .NET kendisi uygun zamanda çalıştırır. 
 
 */