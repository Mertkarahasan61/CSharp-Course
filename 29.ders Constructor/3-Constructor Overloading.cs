namespace _29.ders_Constructor
{
    public class Employee2
    {
        // fields
        public int empID;
        public string empName;

        public string job;
        public static string companyName;

        //Instance constructor   
        public Employee2(int empID, string empName, string job)
        {
            this.empID = empID;
            this.empName = empName;
            this.job = job;
        }
        // constructor overloading   Hepsinin adı aynı: ama parametre sayısı/tipi farklı. İşte buna constructor overloading deniyor. 
        public Employee2(int empID,string empName)
        {
            this.empID = empID;
            this.empName = empName;
        }
        // constructor overloading
        public Employee2()
        {
            empID = 1;
        }

        // static constructor                 
        static Employee2()
        {
            companyName = "ABC Industruyel";  
        }
    }
}



