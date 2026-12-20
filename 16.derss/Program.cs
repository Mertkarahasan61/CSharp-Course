
using _16.ders_Sınıf;

// private yapmamıza rağmen eriştik   Çünkü aslında private field’lara dışarıdan direkt erişmedin. Dışarıdan eriştiğin şeyler public olan Set ve Get methodları.
// Sen private alana doğrudan girmiyorsun; public method aracılığıyla işlem yaptırıyorsun 
class Sample
{
    static void Main()
    {

        const string isim = "Merhaba";
        Product product1, product2, product3;

        product1 = new Product();
        Product.SetTotalNoProducts(Product.GetTotalNoProducts() + 1);  // 1             //Product.TotalNoProducts++; eskiden böyleydi şimdi ve hatırlatma bu class dan alır çünkü staticde ortaktı alınan değer
        product2 = new Product();
        Product.SetTotalNoProducts(Product.GetTotalNoProducts() + 1);          // 2        // Product.TotalNoProducts++;
        product3 = new Product();
        Product.SetTotalNoProducts(Product.GetTotalNoProducts() + 1);   // 3    // böylelikle methodla ulaşıyoruz doğrudan ulaşmıyoruz

        product1.SetProductID(1001);    
        product1.SetProductName("Mobile");
        product1.SetCost(20000);
        product1.SetQuantityInStock(1200);

        product2.SetProductID(1002);
        product2.SetProductName("Laptop");   
        product2.SetCost(45000);
        product2.SetQuantityInStock(3400);

        product3.SetProductID(1003);
        product3.SetProductName("Speakers");
        product3.SetQuantityInStock(36000);
        product3.SetQuantityInStock(800);




        product1.CalculateTax(percentage:9.2);   // değerleri yazdık bide şu var sen hangi parametreye ne değer verdiğini bilmek için parametre:9.2 yazabilirsin zorunlu değil ama anlamak için normalde sırayla atıyoun değerleri zaten
        product2.CalculateTax(percentage:7.4);
        product3.CalculateTax(percentage:15.2);   // geçerli parametre olması lazım tabikide





        System.Console.WriteLine(isim);
        System.Console.WriteLine("ProductID: " + product1.GetProductID());
        System.Console.WriteLine("productName: " + product1.GetProductName());  
        System.Console.WriteLine("cost: " + product1.GetCost());
        System.Console.WriteLine("quantitylnStock: " + product1.GetQuantityInStock());
        System.Console.WriteLine("Tax: " + product1.GetTax());
        System.Console.WriteLine("Date: " + product1.GetDateOfPurchase());
        System.Console.WriteLine(" ");
        System.Console.WriteLine("ProductID: " + product2.GetProductID());
        System.Console.WriteLine("productName: " + product2.GetProductName());
        System.Console.WriteLine("cost: " + product2.GetCost());
        System.Console.WriteLine("quantitylnStock: " + product2.GetQuantityInStock());
        System.Console.WriteLine("Tax: " + product2.GetTax());
        System.Console.WriteLine("Date: " + product2.GetDateOfPurchase());

        int total = Product.GetTotalQuantity(product1, product2, product3);  // sonuç total değerine eşitlenir
        
                                                 // artık bu iptal onun yerine yaptık product1.GetQuantityInStock() + product2.GetQuantityInStock() + product3.GetQuantityInStock();
        System.Console.WriteLine("Total " + total);   // yazdırılır
        System.Console.WriteLine("Total No Product " + Product.GetTotalNoProducts());  // böyle yazdırdık
        System.Console.WriteLine("Category Name: " + Product.CategoryName);





    }





}


