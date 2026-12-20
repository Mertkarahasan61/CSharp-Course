using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class SalesMan2 : Employee1 
    {
        // field 
        private string _region;

        // child constructor  simdi ekledik
        public SalesMan2(int empID,string empName,string location,string region):base(empID, empName, location) 
        {
            _region=region;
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

        public long GetSalesOfTheCurrentMonth()
        {
            return 1000;
        }
    }
}
