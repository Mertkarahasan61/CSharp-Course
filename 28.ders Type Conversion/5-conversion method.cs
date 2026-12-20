class Conversion
{
    static void Main()
    {  
        int a = 1000;   // Convert  daha genel bir dönüştürme sınıfıdır. Farklı tipler arasında dönüşüm yapabilir: zellikle null değerini, farklı şekilde yönetebilir.

        string b;
        
        b=System.Convert.ToString(a);

        System.Console.WriteLine(b); // string 1000 cikar 


        string s = "25";
        int number = Convert.ToInt32(s);

        Console.WriteLine(number);


        int c = 50;
        double d = Convert.ToDouble(c);

        Console.WriteLine(d);


        string f = null;

        int z = Convert.ToInt32(f);

        Console.WriteLine(z);  // 0 cikar  bu parse de olmaz

    }
}

/* özetle 
      * Implicit	double b = a;	C# otomatik çevirir
        Explicit/Casting	int b = (int)a;	Sen türü açıkça belirtirsin
        Parse	int.Parse("25")	String'i tipe çevirir, hata verebilir
        TryParse	int.TryParse("25", out n)	Dener, true/false döndürür
        Convert	Convert.ToInt32("25")	Hazır dönüşüm metodu kullanır   */