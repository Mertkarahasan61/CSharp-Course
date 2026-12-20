using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public interface ILoanable
    {
        int LoanPeriod { get; set; }  // propertyler de ; koymicakmışız abstract method gibi düşündüm 
        string Borrower {  get; set; }

        void Borrow();
        void Return();
    }
}
