using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class Book:ILoanable,IPrintable
    {   
        private int _LoanPeriod;
        private string _Borrower;

        private string _Author;
        private string _Title;
        private string _ISBN;
        
        public Book()
        {
            _LoanPeriod = 21;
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
        public string Borrower {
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
        Title + " kitabını " + Borrower +
        " " + LoanPeriod + " günlüğüne ödünç aldı.");
        }
        public void Return()
        {
            Console.WriteLine(Borrower + " " + Title + " kitabını iade etti.");
            Borrower = "";
        }
    
        public string Author
        {
            get
            {
                return _Author;
            }

            set
            {
                _Author = value;
            }
        }

        public string Title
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

        public string ISBN
        {
            get
            {
                return _ISBN;
            }

            set
            {
                _ISBN= value;
            }
        }
        public void Print()
        {
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Author: " + Author);
            Console.WriteLine("ISBN: " + ISBN);
            Console.WriteLine("Loan Period: " + LoanPeriod);
        }











    }
}
