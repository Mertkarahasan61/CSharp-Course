using System;
using System.Collections.Generic;
using System.Text;

using _30.ders_Properties_and_Indexers_Sınıf;

namespace _30.ders_Properties_Indexers_ana
{
    public class Program7
    {
        static void Main()
        {
           Car c=new Car();
           System.Console.WriteLine(c[0]);  // public string this[int index] bu anlama geliyodu çıkan sonucun her elemanı string index int this de nesne 
            c[0] = "Meraba";            // this._brands[index]=value deki value değeri burda 
            System.Console.WriteLine(c[0]);  














        }
    }
}
