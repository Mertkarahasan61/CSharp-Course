using _11.ders_sınıf;

class Sample
{
    static void Main()
    {
        // create nesne değişkenleri
        Product product1, product2,product3;
        // create nesne(object)
        product1 = new Product();   // 3 ayrı nesne oluşturduk  ama varsayılan değerleri 0 null 0 0 
        product2= new Product();
        product3 = new Product();
        // initalize field
        product1.productID = 1001;   // nesneye değerleri atadık yoksa 0 yada null du
        product1.productName = "Mobile";
        product1.cost = 20000;
        product1.quantitylnStock = 1200;
        
        product2.productID = 1002;
        product2.productName = "Laptop";
        product2.cost = 45000;
        product2.quantitylnStock = 3400;

        product3.productID = 1003;
        product3.productName = "Speakers";
        product3.cost = 36000;
        product3.quantitylnStock = 800;


        System.Console.WriteLine("ProductID: " + product1.productID);    // yazdirdik
        System.Console.WriteLine("productName: " + product1.productName);
        System.Console.WriteLine("cost: " + product1.cost);
        System.Console.WriteLine("quantitylnStock: " + product1.quantitylnStock);

        System.Console.WriteLine(" ");
        System.Console.WriteLine("ProductID: " + product2.productID);
        System.Console.WriteLine("productName: " + product2.productName);
        System.Console.WriteLine("cost: " + product2.cost);
        System.Console.WriteLine("quantitylnStock: " + product2.quantitylnStock);
    }
}
    
public  class InternationalProduct : Product
{
    public void Method2()
    {
        // productID= olamaz gecerli değil
        productName = "abc";  // cocuk sınıfta (alt sınıfta) protected oluyor
        // cost = 2000;  private protected olmuyor farklı projede
        // cost1=20000;  internal başka projede olmuyor 
        cost2 = 200000;  // farklı projede de oluyor protected internal
    
    }
}

public class OtherClass2
{
    public void Method1()
    {
        Product product = new Product();
        // product.producID = 1003; private olduğu için başka sınıfta olamaz
        //  product.productName = "abc"; buda geçerli değil  // başka sınıfta olamaz producted
        // product.cost=2000; private protected olmuyor 
        // product.cost1 = 1000; internal başka projede olmuyor 
        // product.cost2 = 2000;   farklı sınıf farklı projede olmuyor 
    } 
}