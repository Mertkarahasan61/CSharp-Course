using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public  class SalesMan:Employee // employee nin public özelliklerine sahip oldu 
    {
        // field 
        private string _region;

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
