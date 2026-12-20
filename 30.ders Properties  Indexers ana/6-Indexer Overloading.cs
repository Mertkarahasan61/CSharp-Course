using _30.ders_Properties_and_Indexers_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;

namespace _30.ders_Properties__Indexers_ana
{
    public class Program8
    {
        static void Main()
        {
            Car1 c = new Car1();
            System.Console.WriteLine(c["first"]);

            c["second"] = "merhaba";   // this._brands[Array.IndexOf(_names, name)]=value;  c["second"] yazarak önce _brandsin içini bulduk sonra brandsi değiştirdik 

            System.Console.WriteLine(c[1]);  // this._brands[index] = value;  buda buranın













        }
    }




}
