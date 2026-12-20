class Program
{
    static void Main()
    {
        //  sbyte
        sbyte a = 10;   // sbyte çok daha küçük bir aralığa sahip: yani sbyte içinde bulunabilecek her değer int'in içine kesinlikle sığar.
        int b = a;     // Burada veri kaybı ihtimali yok, ben otomatik çevirebilirim.”

        int c = 20;
        double d = c;   // double intten daha büyük aralığı tutar

        char g = 'A';
        int f = g; 

        System.Console.WriteLine(f);  // ASCII değeri gözükür 
    
    
    }
}
