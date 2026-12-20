
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _30.ders_Properties_and_Indexers_Sınıf
{
    public class DebitCard
    {
        private string _Pin;

        public string Pin
        {
            set
            {
                if (value.Length == 4 || value.Length == 6)
                {
                    bool Alldigits = true;
                    foreach(char i in value){
                        if (char.IsDigit(i) == false)
                        {   
                            Alldigits = false;
                            System.Console.WriteLine("Hatalı sadece sayi girin");
                        }
                    
                    }
                    if (Alldigits == true)
                    {
                        _Pin = value;

                    }
                }
                else
                {
                    System.Console.WriteLine("Lütfen 4 veya 6 sayılık  sayılar girin");
                }
            }
            get
            {
                return _Pin;
            }
        
        
        }


       





    }
}


