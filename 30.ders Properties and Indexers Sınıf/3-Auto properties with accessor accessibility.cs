using System;
using System.Collections.Generic;
using System.Text;

namespace _30.ders_Properties_and_Indexers_Sınıf
{
    public class Employee5
    {

        private int _empID;
        private string _empName;

        private string _job;
        private static string _companyName;

        private double _salary; 

        private double _tax;



        // automatic properties
        public string NativePlace { get; set; }  //  C# arka planda değeri saklamak için field’ı kendisi oluşturur.

        public string NativePlace2 { internal get; set; }  // get aynı projede çalışcak sadece set her yerde çalışır 

        public double Salary
        {
            get   
            {
                return _salary;  
            }

        }
        
        public Employee5()
        {
            this._salary = 1000; 
        }

        
        public double Tax
        {
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _tax = value;
                }
            }
        }

        public int EmpId
        {
            set
            {
                if (value > 100)
                {
                    _empID = value;
                }
            }
            get
            {
                return _empID;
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

        public string Job
        {
            set
            {
                _job = value;
            }
            get
            {
                return _job;
            }
        }


        public static string CompanyName
        {
            set
            {
                if (value.Length <= 20)
                {
                    _companyName = value;
                }
            }
            get
            {
                return _companyName;
            }
        }

        public double CalculateNetSalary()
        {
            double t = Salary - _tax;  
            return t;                   
                                       
        }

    }
}





