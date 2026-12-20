namespace _29.ders_Constructor
{
    public class Employee3
    {
        
        public int empID;
        public string empName;

        public string job;
        public static string companyName;

        
        public Employee3(int empID, string empName, string job)
        {
            this.empID = empID;
            this.empName = empName;
            this.job = job;
        }
        
        public Employee3(int empID, string empName)
        {
            this.empID = empID;
            this.empName = empName;
        }
        
        public Employee3()  // buna bak sonra maine geç
        {
            empID = 1;
        }

                       
        static Employee3()
        {
            companyName = "ABC Industruyel";
        }
    }
}



/* Son notlar
 * 
 * Instance constructor hem normal (instance) hem de static üyeye erişebilir.
 * 
 * class Employee
{
    public string name;              // instance
    public static string company;    // static

    public Employee()
    {
        name = "Mert";               // ✅ instance field
        company = "ABC";             // ✅ static field
    }
}
 * 
 * Ama static constructor normal instance field'a doğrudan erişemez:
 * 
 * class Employee
{
    public string name;
    public static string company;

    static Employee()
    {
        company = "ABC";     // ✅
        name = "Mert";       // ❌
    }
}
 *  anca böle erişir eski konulardaki gibi
 *  class Employee
{
    public string name;
    public static string company;

    static Employee()
    {
        company = "ABC";

        Employee emp = new Employee();

        emp.name = "Mert";
    }

    public Employee()
    {
    }
}
 * 
 * 
 * 
 *                                                              */