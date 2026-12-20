namespace _29.ders_Constructor
{
   public class Employee
    {
        // fields
        public int empID;
        public string empName;

        public string job;

        // constructor                     // constructorun görevi Diğer Classta veya herhangi bi yerde Employee nesnesi oluşturulurken, o nesnenin başlangıç bilgilerini almak ve field’lara yerleştirmek.
        public Employee(int empID,string empName,string job)   // değerleri nesne oluşturup ileticez 
        {
            this.empID = empID;  // parametreden geleni classın fieldine eşitledik 
            this.empName = empName;
            this.job = job;
        }
    }
}
/*  
 *  Constructor olmasaydı mesela şöyle yapmak zorunda kalabilirdin:       
 *  
 *  
 *  Employee emp1 = new Employee();

                emp1.empID = 101;
                emp1.empName = "Mert";
                emp1.job = "Bilgisayar Mühendisi";

            Constructor sayesinde bunları nesneyi oluştururken tek seferde veriyorsun:
            Employee emp1 = new Employee(101, "Mert", "Bilgisayar Mühendisi");
 *      Constructor, new ile nesne oluşturulduğunda otomatik çalışan ve genellikle nesnenin başlangıç değerlerini field’lara atayan özel yapıdır.
 *  
 *  Constructor, nesne oluşturulurken bir kere çalışır ve başlangıç değerlerini verir
 *  Get/Set, nesne oluşturulduktan sonra istediğin zaman değer okumak veya değiştirmek için kullanılır.
 *  Bir değer constructor’dan sonra hiç değişmesin istiyorsan o ayrı konu; mesela readonly kullanabilirsin.
 *                                                              */