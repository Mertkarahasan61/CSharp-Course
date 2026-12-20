using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{


    public class SalesMan1 : IEmployee
    {
        // field 
        private string _region;
        private int _empID;  // bunları ekledik
        private string _empName;
        private string _location;

        public int EmpID     // aynılarını yazdık
        {                               
            get
            {   
                
                return _empID;
            }
            set
            {

                if (value >= 500 && value <= 1000)  // koşul ekledik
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
        public SalesMan1(int empID, string empName, string location, string region) 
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

        public  string GetHealthInsuranceAmount()   // salesmanda ilk başta bu yoktu eğer olmazsa hata verir çünkü abstract şu anlama geliyor  Employeedan miras alan normal bir class, bu methodu yazmak zorunda. Child normal class ise override etmek ZORUNDA ✅ bu virtualda zorunlu değildi olmasada olurdu 
        {
            return "Healt Insurance Amount is Salesman" + 1500;
        }

        public long GetSalesOfTheCurrentMonth()
        {
            return 1000;
        }
    }
}


