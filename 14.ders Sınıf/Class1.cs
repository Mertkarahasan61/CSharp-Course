namespace _14.ders_Sınıf;

public class Product
{
    public int productID;
    public string productName;
    public double cost;
    public double cost1;
    public double cost2;
    public double tax;   // yeni ekledik vergi methodda kullancaz
    public static int TotalNoProducts;  
    public int quantitylnStock;

    public const string CategoryName = "Electronic";  
    public readonly string dateOfPurchase;  
    // Constructor
    public Product()
    {
        dateOfPurchase = System.DateTime.Now.ToShortDateString(); 
    }

    // method
    public void CalculateTax()
    {
        double t; // t burada yerel değişken
        if (cost <= 20000)  // ana clasın içinde fonksiyon olduğu için direkt cost yazabildik
        {
            t = cost * 10 / 1000;
        }

        else
        {
            t = cost * 12.5 / 100;
        }

        tax = t;  // tax da ana clas içindeydi direkt kullanıldı    Product class’ının içinde tanımlı bir instance method. static method için aynı değil. static method, cost gibi nesneye ait field’a doğrudan erişemez.

        // şimdi methodumuzu programcs de çağıralım   
    }




}