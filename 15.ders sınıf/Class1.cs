namespace _15.ders_sınıf;

public class Product
{
    public int productID;
    public string productName;
    public double cost;
    public double cost1;
    public double cost2;
    public double tax;
    public static int TotalNoProducts;
    public int quantitylnStock;

    public const string CategoryName = "Electronic";
    public readonly string dateOfPurchase;

    // Constructor
    public Product()
    {
        dateOfPurchase = System.DateTime.Now.ToShortDateString();
    }

    // Set Metodu productID için
    public void SetProductID(int value)  // mesela Product product1 = new Product();  product1.SetProductID(1001); burada 1001 değeri metoda gider.
    {                                     // Yani value geçici olarak dışarıdan gelen değeri tutuyor.
                                          // Bu yüzden şu ikisi mantıken benzer:  product1.productID = 1001;   product1.SetProductID(1001);
                                          // Ama Set metodu kullanmanın avantajı şu: araya kontrol koyabilirsin. if koyabilirsin mesela


        productID = value;   // ayrıca ana classın içinde diye direkt productID diyebildik

    }

    // get metodu productId için
    public int GetProductID()
    {

        return productID;    // productId değerini fonkiyona döndürcek
    }


    public void SetProductName(string value)
    {
        productName = value;
    }

    public string GetProductName()
    {
        return productName;
    }


    public void SetCost(double value) 
    {
        cost= value;
    }

    public double GetCost()
    {
        return cost;
    }


    public void SetTax(double value)
    {
        tax = value;
    }

    public double GetTax()
    {
        return tax;
    }

    public void CalculateTax()
    {
        double t; 
        if (cost <= 20000)  
        {
            t = cost * 10 / 1000;
        }

        else
        {
            t = cost * 12.5 / 100;
        }

        tax = t; 
          
    }

    public void SetQuantityInStock(int value)
    {
        quantitylnStock = value;
    }
    
    
    public int GetQuantityInStock()
    {

        return quantitylnStock;    // productId değerini fonkiyona döndürcek
    }


    public string GetDateOfPurchase()  // sadece get dedik çünkü constructorda tanımladık zaten C# izin vermez. Çünkü constructor bittikten sonra readonly field değiştirilmemeli.
    {
        return dateOfPurchase;
    }













}