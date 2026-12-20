using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Manager4 : Employee3
    { // field         



        private string _departmentName;

        // constructor child class
        public Manager4(int empId, string empName, string location, string departmentName) : base(empId, empName, location)
        {
            _departmentName = departmentName;
        }

        //buraya ekleme yapcaz employee deki methodada virtual eklemiştik burayada override eklicez ve aynı isim olmak zorunda parametreside aynı olmak zorunda tıpki method hiding gibi
        public override string GetHealthInsuranceAmount()    // buradaki override şu demek “Parent’taki GetHealthInsuranceAmount() methodunun davranışını değiştiriyorum.”
        {                                                              
             // isteğe bağlı base ile parenttekinide çalıştırabiliriz
             System.Console.WriteLine(base.GetHealthInsuranceAmount()); // parentin methoduna gider çalıştırır sonucu verir sonra alt satıra geçer 
            return "Healt Insurance Amount is Manager " + 1500;     
            // şimdi program cs bak
        }




        // property
        public string DepartmentName
        {
            set
            {
                _departmentName = value;
            }
            get
            {
                return _departmentName;
            }

        }

        // method 

        public long GetTotalSalesOfTheYear()
        {
            return 10000;
        }
    }
}
