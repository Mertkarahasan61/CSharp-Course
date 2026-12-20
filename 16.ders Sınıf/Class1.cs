namespace _16.ders_Sınıf
{


    public class Product
    {
        private int productID;
        private string productName;
        private double cost;
        public double cost1;
        public double cost2;    // private yaptık  ve sonra program cs ye bak gene çalışıyo
        private double tax;
        private static int TotalNoProducts;  // private yaptık
        private int quantitylnStock;

        public const string CategoryName = "Electronic";
        private readonly string dateOfPurchase;

        // Constructor
        public Product()
        {
            dateOfPurchase = System.DateTime.Now.ToShortDateString();
        }

        // Set Metodu productID için
        public void SetProductID(int productID)
        {




            this.productID = productID;     // this yazarak aynı isimde olanlardan hangisinin nesnesin field'ı olduğunu anlar 
                                            // özellikle field ile parametrenin adı aynıysa çok işe yarar:
        }

        // get metodu productId için
        public int GetProductID()
        {

            return productID;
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
            cost = value;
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

        public void CalculateTax(double percentage=4.5)   // sondan 2. buraya bak diğerlerine baktıktan sonra percentage diye geçiçi parametre ekledik
        {                                                   // program csde  product1.CalculateTax(); bunun içine değer koyucaz
            double t;                                     // bu parametreye değer gönderilmezse varsayılan olarak 4.5 kullan demek.
            if (this.cost <= 20000)
            {
                t = cost * 10 / 1000;
            }

            else
            {
                t = cost * percentage / 100;
            }

            tax = t;

        }

        // son olarak buraya bak method overloading kısmı  
        // aynı isimle 2 fonksiyon var birinin parametre sayısı 2 diğerinin 1  eğer 2 değer vererek çağırma yapılırsa burası çalışcak tek değer verilirse üstteki çağırılcak 
        public void CalculateTax(double cost,double percentage)
        {
            double t;                                   
            if (cost <= 50000)  // thisi kaldırdık çünkü  this.cost  dediğinde C# bu nesnenin field'ını anlar.  Örneğin:  product1.SetCost(20000);  this.cost = 20000   → product1'in field'ı    ama product1.CalculateTax(50000, 10); cost      = 50000   → metoda gönderdiğimiz parametre   cost  dediğinde C# parametreyi anlar.
            {                    // Dolayısıyla hocan eğer artık vergiyi metoda gönderilen cost üzerinden hesaplamak istiyorsa, thisi silmesi doğru:
                t = cost * 5 / 1000;
            }
            // Bir de şu önemli: overloading sadece parametre sayısı farklı olunca olmaz. Parametre türleri farklı olursa da parametre sayısı, türü ve sırası.  sırasıda önemli int x string y  diğeride string x int y  
            else
            {
                t = cost * percentage / 100;
            }

            tax = t;
        }
        public void SetQuantityInStock(int value)
        {
            quantitylnStock = value;    // hatırlatma value geçiçi değişken programcsden gelen product1.Setquantityınstock(1200) deki 1200 valueye eşit olur sonra quantitystocka eşitlenir bunun nesneye ait olduğunu anlar c# this.quantitystock da yazılabilirdi  sonra nesnede artık 1200 yazılı product1 de  onuda getle çağırabiliyoruz göstermek için
        }


        public int GetQuantityInStock()
        {

            return quantitylnStock;
        }


        public string GetDateOfPurchase()
        {
            return dateOfPurchase;
        }

        // static method yeni ekledik şimdi anlatcak
        public static void SetTotalNoProducts(int value)
        {
            TotalNoProducts = value;
        }

        public static int GetTotalNoProducts()   //  Static field'da: Product.SetTotalNoProducts(3); yazabiliyoruz  Normal field'da:  product1.SetProductID(1001); 
        {
            return TotalNoProducts;
        }
        // şimdi program csye bak


        // not static fieldde normal fonksiyon method varsa biz bunu nesneden çağırcaz product1 gibi. classdan çağırmicaz
        // normal method, static field’a erişebilir.

        // static method normal fielda direkt erişemez Product product1=new Product() yapmak lazım çünkü hangi nesne adına yazıcağını bilemez object1 mi object 2 mi  o direkt classdan alır çünkü hepsi ortaktır
        // bu yüzden static methodlarda this de yoktur çünkü this hangi objecti gösterdiğini sölüyodu 

        // normal fieldi static fonksiyon yöntemine yazdık sonra onu çağırırken classtan  çağırcaz
        // Çağırma şeklini METHOD belirler:


        // toplam için static method yapcaz 
        // daha önce toplamı program cs de product1. + product2. felan diye yapmıştık onu düzeltcez 
        public static int GetTotalQuantity(Product product1, Product product2, Product product3)  // program cs tarafında 3 tane nesne gönderiyoruz bu fonksiyona o yüzden Product yazıyoruz aynı tür olmak zorunda 
        {
            return product1.GetQuantityInStock() + product2.GetQuantityInStock() + product3.GetQuantityInStock();  // setle yazmıştık nesneye getle çağırdık

            
        }

        // not eğer bunu static yapmasaydık  int total = product1.GetTotalQuantity(product1, product2, product3); program csde böle olcaktı çünkü method türüne göre çağırılır  static method  → class'tan çağrılır   normal method  → nesneden çağrılır





    }


}