using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{

    public interface IEmployee2: Iperson2 // // Bir interface, başka bir interface’ten miras alabilir. Böylece parent interface’teki üyeleri de kendi sözleşmesine dahil eder.
    {           // PERSONUN SÖZLEŞMESİ EMPLOYEYE MİRAS VERİLDİ 


        // method 
        string GetHealthInsuranceAmount();



        // auto property
        int EmpID { get; set; }


        string EmpName { get; set; }



        string Location { get; set; }


    }
}












