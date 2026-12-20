using _14.ders_Sınıf;

class Sample
{
    static void Main()
    {
        // local değişkenler
        const string isim = "Merhaba";  // bu fonksiyonun içinde değiştirelemez sabit bir değişkendir direkt isim diye kullanabiliriz 
        // create nesne değişkenleri
        Product product1, product2, product3;
        // create nesne(object)
        product1 = new Product();   // 3 ayrı nesne oluşturduk  ama varsayılan değerleri 0 null 0 0 
        Product.TotalNoProducts++;  // ilk değeri 0 dı şimdi 1 oldu  TotalNoProducts static olduğu için Product sınıfının kendisine ait.  product1.TotalNoProducts++; olmaz
        product2 = new Product();
        Product.TotalNoProducts++;  // 2 
        product3 = new Product();
        Product.TotalNoProducts++;  // 3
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


        // call method 

        product1.CalculateTax();  // farklı class olduğu için ve farklı proje product1. kullanmak zorundayım 
        product2.CalculateTax();   // her birinin tax değeri farklı olabilir voidle tanımladığımız için geri dönüş değeri olmicak buraya bi değer çıkmicak ama değer nesneye atancak tax değeride var artık nesnelerde
        product3.CalculateTax();
        // ama product1.tax yazarsak değeri görebiliriz alta yazıyoruz
        // çok önemli eğer bu method fonksiyonlarını çağırmasaydık 0 gözükcekti değer çağırmak zorundayız 
        //sadece metodu tanımladığında çalışmıyor.  kod ancak metodu çağırdığın anda çalışıyor.
        /////

        System.Console.WriteLine(isim);
        System.Console.WriteLine("ProductID: " + product1.productID);    // yazdirdik
        System.Console.WriteLine("productName: " + product1.productName);
        System.Console.WriteLine("cost: " + product1.cost);
        System.Console.WriteLine("quantitylnStock: " + product1.quantitylnStock);
        System.Console.WriteLine("Tax: " + product1.tax);    // burda yazdırdık çağırılan fonksiyonu
        System.Console.WriteLine(" ");
        System.Console.WriteLine("ProductID: " + product2.productID);
        System.Console.WriteLine("productName: " + product2.productName);
        System.Console.WriteLine("cost: " + product2.cost);
        System.Console.WriteLine("quantitylnStock: " + product2.quantitylnStock);
        System.Console.WriteLine("Tax: " + product2.tax);  // burda yazdırdık çağırılan fonksiyonu

        int total = product1.quantitylnStock + product2.quantitylnStock + product3.quantitylnStock;
        System.Console.WriteLine("Total " + total);  // toplamı verdi 3 nesnenin 
        System.Console.WriteLine("Total No Product " + Product.TotalNoProducts);  // 3 olcak
        System.Console.WriteLine("Category Name: " + Product.CategoryName);  // bunuda direkt sınıftan alıyoruz 
        System.Console.WriteLine("Date: " + product1.dateOfPurchase);




    }





}
