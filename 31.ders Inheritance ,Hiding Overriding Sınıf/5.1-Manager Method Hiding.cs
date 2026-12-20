using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Manager3 : Employee2  
    { // field         
      


        private string _departmentName;

        // constructor child class
        public Manager3(int empId, string empName, string location, string departmentName) : base(empId, empName, location)  
        {                                                              
            _departmentName = departmentName;   
        }

        //employee de olan methodun aynısından  isim olarak ekledik  Method Hiding için new eklicez 
        public new string  GetHealthInsuranceAmount()   // Child class, parent class’taki bir method ile aynı isimde kendi methodunu yazar ve parent’taki methodu “gizler”.
        {                                                           // new yazmasan da child’daki method parent’takini hide etmiş olur.
                                                                    // Fakat new yazınca bunu özellikle yaptığını söylüyorsun:
            return "Healt Insurance Amount is Manager " +  1500;     // new yoksa da hiding olur, sadece warning gelir.
                                                                          // new varsa hiding bilinçli yapılmış olur ve warning kalkar.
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
