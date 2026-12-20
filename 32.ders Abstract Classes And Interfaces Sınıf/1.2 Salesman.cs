using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    
    
        public class SalesMan : Employee
        {
            // field 
            private string _region;

            // child constructor 
            public SalesMan(int empID, string empName, string location, string region) : base(empID, empName, location)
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

        public override string GetHealthInsuranceAmount()   // salesmanda ilk başta bu yoktu eğer olmazsa hata verir çünkü abstract şu anlama geliyor  Employeedan miras alan normal bir class, bu methodu yazmak zorunda. Child normal class ise override etmek ZORUNDA ✅ bu virtualda zorunlu değildi olmasada olurdu 
        {
            return "Healt Insurance Amount is Salesman" + 1500;
        }

        public long GetSalesOfTheCurrentMonth()
            {
                return 1000;
            }
        }
    }


