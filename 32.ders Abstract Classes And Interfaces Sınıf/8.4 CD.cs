using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class CD : ILoanable, IPrintable
    {
        private int _LoanPeriod;
        private string _Borrower;

        private string _Artist;
        private string _Title;
        private int _NumberOfTracks;

        public CD()
        {
            _LoanPeriod = 14;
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
        Title + " CD sini " + Borrower +
        " " + LoanPeriod + " ödünç aldı.");
        }
        public void Return()
        {
            Console.WriteLine(Borrower + " " + Title + " CD'sini iade etti.");
            Borrower = "";
        }

        public string Artist
        {
            get
            {
                return _Artist;
            }

            set
            {
                _Artist = value;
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

        public int NumberOfTracks
        {
            get
            {
                return _NumberOfTracks;
            }

            set
            {
                _NumberOfTracks = value;
            }
        }
        public void Print()
        {
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Artist: " + Artist);
            Console.WriteLine("Number Of Tracks: " + NumberOfTracks);
            Console.WriteLine("Loan Period: " + LoanPeriod);
        }











    }
}
