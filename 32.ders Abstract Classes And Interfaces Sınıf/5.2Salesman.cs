using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{


    public class SalesMan2 : IEmployee
    {
        // field 
        private string _region;
        private int _empID;  
        private string _empName;
        private string _location;

        public int EmpID    
        {
            get
            {

                return _empID;
            }
            set
            {

                if (value >= 500 && value <= 1000)  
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



        // child constructor 
        public SalesMan2(int empID, string empName, string location, string region)
        {
            this._empID = empID;
            this._empName = empName;
            this._location = location;
            this._region = region;
        }
        // property
        public string Region
        {
            get
            {
                return _region;
            }
            set
            {
                _region = value;
            }
        }

        public string GetHealthInsuranceAmount()   
        {
            return "Healt Insurance Amount is Salesman" + 1500;
        }

        public long GetSalesOfTheCurrentMonth()
        {
            return 1000;
        }
    }
}


