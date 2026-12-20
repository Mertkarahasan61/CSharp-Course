using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Employee3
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

        //method buraya ekleme yapcaz 
        public virtual string GetHealthInsuranceAmount()  // buradaki virtual “Bu method child class tarafından override edilebilir.” yani geçersiz kılınabilir
        {
            return "Healt Insurance Amount is Employee " + 500;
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