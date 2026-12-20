using System;
using System.Collections.Generic;
using System.Text;

namespace _30.ders_Properties_and_Indexers_Sınıf
{
    public class Car
    {       
        // private field 
        private string[] _brands = new string[] { "BMW", "Skoda", "Honda" };  // string[]  Bunun bir string dizisi olduğunu söyler.  new string[]  Yeni bir string dizisi oluşturuyor.    new string[] burada opsiyonel. C# zaten soldaki string[] kısmından bunun string dizisi olduğunu anlayabiliyor.


        // public indexers
        public string this[int index]  // diziden 1 elemanın türü string  dizinin indexide int olcakmış bunu diyo   ayrıca this Bu nesnenin kendisi [] ile kullanılabilsin diyo Mesela:  Car car = new Car();  sonra car[0]  yazabiliyorsun.  İşte car[0] çağrısı indexer’daki:  this[int index] 
        {
            set
            {
                this._brands[index] = value; // this sart değil burada 
            }

            get
            {
                return _brands[index];
            }
        }

        // not indexersler static olamaz ve ref out alamazlar 





    }
}


