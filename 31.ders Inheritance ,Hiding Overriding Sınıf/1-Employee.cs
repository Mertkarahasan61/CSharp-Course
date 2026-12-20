namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Employee  // çalışanlar parent class olarak düşündük 
    {    
        // fields
        private int _empID;   // önemli nokta: private üyeler child class’tan doğrudan kullanılamaz. Ama protected yaparsan:  child class erişebilir.
        private string _empName;

        private string _location;

        // properties 
        public int EmpID   // böyle erişmesini sağlicaz
        {
            get
            {
                return _empID;
            }
            
            set
            {
                _empID = value;
            }
        
        
        }

        public string EmpName
        {
            set
            {
                _empName = value;
            }
            get
            {
                return _empName;
            }
        
        
        }
        public string Location
        {
            get
            {
                return _location;
            }
            set
            {
                _location = value;
            }
        
        
        }

    }
}
