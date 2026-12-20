using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Manager6 : IEmployee3,Iperson3 
    { // field
        private int _empID;   
        private string _empName;
        private string _location;
        private string _departmentName;

        private System.DateTime _DateOfBirth;  
        public System.DateTime DateOfBirth  
        {
            get
            {
                return _DateOfBirth;
            }

            set
            {
                _DateOfBirth = value;
            }
        }
         int Iperson3.GetAge()   // public olmicak çünkü interfaceden okicak  // bu arada tek getage de bunu karşılar IEmployee3 e = new Manager6(...);  Iperson3 p = new Manager6(...); e.GetAge(); // aynı Manager6.GetAge()    p.GetAge(); // aynı Manager6.GetAge()     
        {                 // Ama iki interface için farklı GetAge davranışı isteseydin ...
            return System.Convert.ToInt32((System.DateTime.Now - _DateOfBirth).TotalDays / 365);


        }
        int IEmployee3.GetAge()   // buda Iemployee için  Explicit implementation yapılan üye sadece interface gözüyle bakıldığında erişilebilir.
        { // Manager m = new Manager(); m.Work()             ❌ çalışmaz


            return 20;


        }

        public int EmpID    
        {
            get
            {
                return _empID;
            }
            set
            {
                if (value >= 1000 && value <= 2000)
                {
                    _empID = value;
                }

            }
        }


        public string EmpName 
        {
            get
            {
                return _empName;
            }
            set
            {
                _empName = value;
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





        // constructor child class
        public Manager6(int empId, string empName, string location, string departmentName)
        {
            this._empID = empId;
            this._empName = empName;
            this._location = location;

            this._departmentName = departmentName;
        }

        // method implemention interface methoddan
        public string GetHealthInsuranceAmount()
        {


            return "Healt Insurance Amount is Manager " + 1500;

        }





        public string DepartmentName
        {
            set
            {
                _departmentName = value;
            }
            get
            {
                return _departmentName;
            }

        }

        // method 

        public long GetTotalSalesOfTheYear()
        {
            return 10000;
        }
    }


}


