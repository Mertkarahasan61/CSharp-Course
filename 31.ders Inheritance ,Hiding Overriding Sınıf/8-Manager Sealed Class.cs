using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public sealed class Manager5 : Employee3  // sealed ekledik  sealed bir class’ın artık başka bir class tarafından miras alınmasını engeller. ama hala  başkasından miras alabilir 
    { // field         



        private string _departmentName;

        // constructor child class
        public Manager5(int empId, string empName, string location, string departmentName) : base(empId, empName, location)
        {
            _departmentName = departmentName;
        }

       
        public override string GetHealthInsuranceAmount()   
        {
            
            System.Console.WriteLine(base.GetHealthInsuranceAmount()); 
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

    public class BranchManager2:Manager5   // Manager5 kırmızı gözüküyo çünkü miras alınamaz 
    {

    }
}
