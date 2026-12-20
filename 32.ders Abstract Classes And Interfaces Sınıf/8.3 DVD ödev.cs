using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class DVD : ILoanable, IPrintable
    {
        private int _LoanPeriod;
        private string _Borrower;

        private string _Director;
        private string _Title;
        private int _LengthInMinutes;

        public DVD()
        {
            _LoanPeriod = 7;
        }

        public int LoanPeriod
        {
            get
            {
                return _LoanPeriod;
            }
            set
            {

                _LoanPeriod = value;
            }

        }
        public string Borrower
        {
            get
            {
                return _Borrower;

            }
            set
            {
                _Borrower = value;
            }
        }

        public void Borrow()
        {
            Console.WriteLine(
        Title + " DVD'sini " + Borrower +
        " " + LoanPeriod + " günlüğüne ödünç aldı.");
        }
        public void Return()
        {
            Console.WriteLine(Borrower + " " + Title + " DVD'sini iade etti.");
            Borrower = "";
        }

        public string Director
        {
            get
            {
                return _Director;
            }

            set
            {
                _Director = value;
            }
        }

        public string Title  // bu title inherit aldıklarımızdan değil classın kendine özel o yüzden method isim aynılığı olmuyo
        {
            get
            {
                return _Title;
            }

            set
            {
                _Title = value;
            }
        }

        public int LengthInMinutes
        {
            get
            {
                return _LengthInMinutes;
            }

            set
            {
                _LengthInMinutes = value;
            }
        }
        public void Print()
        {
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Director: " + Director);
            Console.WriteLine("Length In Minutes: " + LengthInMinutes);
            Console.WriteLine("Loan Period: " + LoanPeriod);
        }











    }
}
