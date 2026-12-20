using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Manager1 : IEmployee  // interfacedeki tüm propertyleri methodları yazmak zorundayız mantıken
    { // field
        private int _empID;
        private string _empName;
        private string _location;
        private string _departmentName;
        public int EmpID   // ınterfacedekileri aldım içerisini düzelttim ınterface bize bunları kullan dedi içerisine zorunlu tutmadı koycağım şeyi
        {                               // burada public koymam lazım
            get
            {
                return _empID;
            }
            set
            {    
                if(value>=1000 && value <= 2000)  // koşul ekledik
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



      public   string Location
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



        

        // constructor child class
        public Manager1(int empId, string empName, string location, string departmentName) 
        {
            this._empID = empId;
            this._empName = empName;
            this._location=location;

            this._departmentName = departmentName;
        }

        // method implemention interface methoddan
        public  string GetHealthInsuranceAmount() // çok önemli: biz 2 farklı class birbirinden miras alıyosa parentin methodunu kullanırken override yapıyoruz ama interfacede Burada Manager, IEmployeedan class inheritance yapmıyor. Interface’i implement ediyor. o yüzden override kullanılmaz   
        {                                                                                   


            return "Healt Insurance Amount is Manager " + 1500;

        }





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


/* anlık not 
 * virtual  “Bu methodun gövdesi var ama child isterse kendi versiyonunu yazabil
→ methodun gövdesi vardır  
→ child override etmek zorunda değildir

abstract
→ methodun gövdesi yoktur
→ normal child override etmek zorundadır          */