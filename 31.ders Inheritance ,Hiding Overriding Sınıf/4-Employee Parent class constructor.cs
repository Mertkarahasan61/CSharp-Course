using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Employee1  
    {
        // fields
        private int _empID;  
        private string _empName;

        private string _location;

        // constructor Parent Class Burayı şimdi ekledik      // Parent class constructor: Child class’tan nesne oluşturulurken önce parent class constructor çalışır
        public Employee1(int empID,string empName,string location)  
        {
            this._empID = empID;
            this._empName = empName;
            this._location = location;
        }
        
        
        // properties 
        public int EmpID   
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