using _30.ders_Properties_and_Indexers_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _30.ders_Properties__Indexers_ana
{
    public class Program9

    {
        static void Main()
        {
            DebitCard d=new DebitCard();
            d.Pin = "1234";
            System.Console.WriteLine(d.Pin);
        }
    }
}
