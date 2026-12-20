using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Manager5 :IEmployee2 // Iemployee de Ipersonun sözleşmleride var artık hepsini yazıcaz
    { // field
        private int _empID;   // employenin
        private string _empName;
        private string _location;
        private string _departmentName;

        private System.DateTime _DateOfBirth;  // personun
        public System.DateTime DateOfBirth  // personun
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
        public int GetAge()   // personun
        {
            return System.Convert.ToInt32((System.DateTime.Now - _DateOfBirth).TotalDays / 365);


        }
        public int EmpID    // employenin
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


        public string EmpName // employenin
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



        public string Location  // employenin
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
        public Manager5(int empId, string empName, string location, string departmentName)
        {
            this._empID = empId;
            this._empName = empName;
            this._location = location;

            this._departmentName = departmentName;
        }

        // method implemention interface methoddan
        public string GetHealthInsuranceAmount() { 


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


          