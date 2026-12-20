using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{

    public interface IEmployee3
    {


        // aynı isimli method şimdi ekledik

        int GetAge();  // ekledik



        // method 
        string GetHealthInsuranceAmount();



        // auto property
        int EmpID { get; set; }


        string EmpName { get; set; }



        string Location { get; set; }


    }
}












