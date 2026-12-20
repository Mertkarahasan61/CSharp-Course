class Odev
{
    static void Main()
    {
        byte a = (byte)10;
        short kısa = a;  // short daha buyuk direkt oldu o yüzden  Implicit Casting

        int b = 10;
        short kısa1 = (short)b;  // daha kucuk bir değere dönüştürmek zorla olcağı için  Explicit Casting yaptık

        string c = "10.34";
        double ondalik=double.Parse(c);
        
        bool deci=decimal.TryParse(c,out decimal sayi);
        if (deci == true)
        {
            System.Console.WriteLine(sayi);

        }
        else
        {
            System.Console.WriteLine("Gecersiz");
        }

        decimal d = 20.3M;
        string yazi= Convert.ToString(d);






    }
}
