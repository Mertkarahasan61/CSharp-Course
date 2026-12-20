using System;
using System.Collections.Generic;
using System.Text;

namespace _30.ders_Properties_and_Indexers_Sınıf
{// Indexer overloading = aynı class içinde, farklı parametre tipleri veya farklı parametre sayılarıyla birden fazla indexer yazmak.
    public class Car1
    {
        
        private string[] _brands = new string[] { "BMW", "Skoda", "Honda" };
        private string[] _names = new string[] { "first", "second", "third" };
       
        public string this[int index]  
        {
            set
            {
                this._brands[index] = value; 
            }

            get
            {
                return _brands[index];
            }
        }
        // ındexer overloading 
        public string this[string name]  // mesela mainde car["Ali"] = "Mercedes";  name Ali olcak valuede mercedes 
        {
            set
            {
                this._brands[Array.IndexOf(_names, name)]=value; // Bu, _names dizisinin içinde name değerini arıyor ve Array.IndexOf sayesinde kaçıncı indexte olduğunu buluyor. sonra _brands[1] oluyo mesela buda _brands[1]=value  valuedeki değere eşitliyoruz 2.elemanı
            }
            get
            {
                return this._brands[Array.IndexOf(_names,name)]; // buda sonuçu çıkartıyor 
            }
        }
      





    }
}


