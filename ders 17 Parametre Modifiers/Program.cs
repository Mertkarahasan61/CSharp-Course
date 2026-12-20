using ders_17_sınıf__Parametre_Modifiers;


class Sample
{
    static void Main()
    {
        const string isim = "Merhaba";
        Product product1, product2, product3;

        product1 = new Product();
        Product.SetTotalNoProducts(Product.GetTotalNoProducts() + 1);

        product2 = new Product();
        Product.SetTotalNoProducts(Product.GetTotalNoProducts() + 1);

        product3 = new Product();
        Product.SetTotalNoProducts(Product.GetTotalNoProducts() + 1);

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

        product1.CalculateTax(percentage: 9.2);
        double p = 7.4;  // değişken atadık 
        product2.CalculateTax(p);   //  yerine yazdık
        System.Console.WriteLine(p); // değişti mi diye bakcaz 7.4 hala
        product3.CalculateTax(percentage: 15.2);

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

        int total = Product.GetTotalQuantity(product1, product2, product3);

        System.Console.WriteLine("Total " + total);
        System.Console.WriteLine("Total No Product " + Product.GetTotalNoProducts());
        System.Console.WriteLine("Category Name: " + Product.CategoryName);
    }
}
