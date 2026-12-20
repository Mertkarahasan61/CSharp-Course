namespace _11.ders_sınıf
{   // public class sınıfın kendisinin erişimi    public field → sınıfın içindeki o üyenin erişimi. Bir class public olsa bile içindeki her şey otomatik public olmaz
    public class Product  // public alarak diğer projelerinde erişebilmesini sağladık
    {     // hepsi kendi sınıfında erişilebilir içinde void olur erişilir 
        // Fields
        private int productID;   // private yaparsak sadece o class içinde kullanılabilir başta kullanılamaz 
        // eğer bunlara değer verirsek her nesne (object) için aynı olucak bu istenilen bi durum değil
                                // çünkü her nesnesin ayrı ayrı değerlere sahip olması gerekiyor 
        protected string productName; // class içinde de olur aynı zamanda cocuk sınıflarda da olur
        private protected double cost;
        internal double cost1;
        protected internal double cost2;
        public int quantitylnStock;  // public hepsinde çalışır 
        // Peki public yazmasak çalışır mı?  Bu kod derlenebilir, ama class içerisindeki field'ların varsayılan erişimi private olur.
        
    }

    public class DomesticProduct : Product   // productun alt sınıfıdır  çocuk sınıf
    {
        public void Method1()
        {
            // productID= olamaz gecerli değil
            productName = "abc";  // cocuk sınıfta alt sınıfta protected oluyor
            cost = 1000;  // private protected oluyor alt sınıfta
            cost1 = 10000;  // alt sınıfta erişebilir 
            cost2 = 20000;  // protected internal oluyor alt sınıfta aynı projede
            
        }
    }

    public class OtherClass   
    {
        public void Method1()
        {     // başka class olduğu için product yapmamız gerek çünkü mesela hangi productId yi kullancağını bilmiyo baya bir object yani nesne var hangisi bilmiyo ama direkt classa ait olan staticli değişkeni direkt yazabilirsin çünkü tek 1tane var herkes için ortak
            Product product= new Product();
            // product.producID = 1003; private olduğu için başka sınıfta olamaz
            //  product.productName = "abc"; buda geçerli değil  // başka sınıfta olamaz producted
            // product.cost=100;  olmuyor
            product.cost1 = 1000; // internal baska sınıftada oluyor 
            product.cost2 = 2000; // protected internal farklı sınıftada oluyor aynı projede
        }
    }



    // private
    // → yalnız kendi class'ım


    // protected  → kendi class'ım + child class'lar

    // internal  → aynı proje içinden erişilebilir

    // private protected  Sadece benden miras alan child class'larda ve aynı proje içindeyse erişilebilir. 

    // protected internal   child class OR aynı proje 

    // public  Her yerden erişilebilir. 




}
