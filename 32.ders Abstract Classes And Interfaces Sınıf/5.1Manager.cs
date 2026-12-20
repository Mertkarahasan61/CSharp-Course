using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Manager4 : Employee3,Iperson  // employee yi interface düşün yanlış yazmışım başka bir interface daha ekledik bunlar implement oluyor miras alınmıyor dikkat et yani override olmuyor 
    { // field         
        private System.DateTime _DateOfBirth;  // bunu şimdi ekledik
        public System.DateTime DateOfBirth  // Iperson interfacenin istediklerini koyduk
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
        public int GetAge()   // methodunuda koyduk
        {
            return System.Convert.ToInt32((System.DateTime.Now - _DateOfBirth).TotalDays / 365);


        }

        private string _departmentName;

        // constructor child class
        public Manager4(int empId, string empName, string location, string departmentName) : base(empId, empName, location)
        {
            _departmentName = departmentName;
        }


        public override string GetHealthInsuranceAmount()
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


