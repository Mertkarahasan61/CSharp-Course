using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{


    public class SalesMan3 : Employee3
    {
        // field 
        private string _region;

        // child constructor 
        public SalesMan3(int empID, string empName, string location, string region) : base(empID, empName, location)
        {
            _region = region;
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

        public override string GetHealthInsuranceAmount()  
        {
            return "Healt Insurance Amount is Salesman" + 1500;
        }

        public long GetSalesOfTheCurrentMonth()
        {
            return 1000;
        }
    }
}


