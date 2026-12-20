using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{

    public abstract class Employee3  
    {
        // fields
        private int _empID;
        private string _empName;

        private string _location;

        // constructor
        public Employee3(int empID, string empName, string location)
        {
            this._empID = empID;
            this._empName = empName;
            this._location = location;
        }

        //abstract method   
        public abstract string GetHealthInsuranceAmount(); 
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

 
 
 
 
 
 
 