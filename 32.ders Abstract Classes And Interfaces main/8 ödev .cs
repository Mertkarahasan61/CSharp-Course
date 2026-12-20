using _32.ders_Abstract_Classes_And_Interfaces_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_main
{
    public class Program8
    {
        static void Main()
        {

                                                                // eğer Ilonable l = new Book() ile başlatsaydık
            Book b = new Book();                                                              // Book b = l; olmazdı çünkü Iloanable türü. Iloanable CD ye de miras veriyo  b onun CD olma ihtimalinide düşünüp hata verirdi b nin CD türü ile işi yok çünkü
                                                                                              // anca şöyle olurdu Book b=(Book) l;
                                                                                              // burada özelden genele geçiş olduğu için casting yapılır
            b.Author = "mert";                                                              
            b.Title = "Sefiller";
            b.ISBN = "123143131";
            ILoanable l = b;   // // nesne oluşturmada l daha genel olduğu için genelden özele geçebiliyor ama özelden genele geçerken hangisi karışabilir  casting yapılmalı
            l.Borrower = "Mert";                                                                                                           
            l.Return();
            l.Borrow();
            IPrintable p = b;
            p.Print();


            DVD c = new DVD();
            c.Director = "ali";
            c.Title = "Sefiller dvdsi";
            c.LengthInMinutes =15;
            ILoanable ll = c;
            ll.Return();
            ll.Borrow();
            IPrintable pp = c;
            pp.Print();


            CD cc = new CD();
            cc.Artist = "mahmut";
            cc.Title = "Sefiller cdsi";
            cc.NumberOfTracks = 35;
            ILoanable lll = cc;
            lll.Return();
            lll.Borrow();
            IPrintable ppp = cc;
            ppp.Print();























        }                                                       
    }
}
