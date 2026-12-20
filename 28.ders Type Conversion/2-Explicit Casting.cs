using System;
using System.Collections.Generic;
using System.Text;

namespace _28.ders_Type_Conversion
{
    class ExplicitCasting
    {
      static void Main()
        {
            int a = 100;
            float b;
            b = (float)a;  // a yı floata çevirdi b ye aktardı ama direkt b=a da olurdu çünkü float daha kapsamlı intden

            System.Console.WriteLine(b);    // 100 çıkar gereksiz 0ları göstermez float 

            double price = 49.95;
            int wholePrice = (int)price;  // Burada explicit casting yapmamızın sebebi, double → int dönüşümünde veri kaybı olabilmesi. C# bunu  otomatik yapmak istemiyor. Biz (int) yazarak dönüşümü özellikle istediğimizi söylüyoruz.

            Console.WriteLine(wholePrice); // 49 çıkar 95 veri kaybına uğrar 

            /* casting 
             * (int)
              (short)
            (double)  yöntemleri  kullanılır  */


        }

     
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    }
}
