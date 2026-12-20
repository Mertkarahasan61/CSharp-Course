using System;
using System.Collections.Generic;
using System.Text;



namespace _28.ders_Type_Conversion
{
    class TryParse   // TryParse, bir string değeri başka bir tipe çevirmeyi dener ve programı patlatmadan sonucu sana söyler Parse ile farkı:  int.Parse("abc");  → hata verir.  Ama:  int.TryParse("abc", out int number);  → hata vermez, sadece false döndürür.
    {
        static void Main()
        {

            string s;
            System.Console.WriteLine("Sayi girin");
            s=System.Console.ReadLine();


            // try parse
            bool b=int.TryParse(s, out int n);  // s içindeki yazıyı inte çevirmeyi dene.  "Çevirebildiğin sayıyı n değişkenine koy." 
                                                //  TryParse her zaman bool döndürür.  çevirebilirse true çeviremezse false
            if (b== true)
            {
                System.Console.WriteLine("Başarılı");
                System.Console.WriteLine(n); // sayı döner
            }
            else
            {
                System.Console.WriteLine("Arızalı");
                System.Console.WriteLine(n); // 0 döner

            }




        }


















    }
}
