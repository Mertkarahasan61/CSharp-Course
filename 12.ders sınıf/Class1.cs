namespace _12.ders_sınıf;

public class Product
{
    public int productID;
    public string productName;
    public double cost;
    public double cost1;
    public double cost2;
    public static int TotalNoProducts;  // bütün nesneler aynı değeri kullanır. anlamına gelir normalde static olmasa her objectin başka değeri olabilirdi static: Bir üyenin nesneye değil sınıfa ait olmasını sağlar. Tüm nesneler aynı static değeri paylaşır ve sınıf adıyla erişilir. değeri değişir
    public int quantitylnStock;

    public const string CategoryName = "Electronic";  // const demek bu değişkenin değeri sabittir, sonradan değiştirilemez demek  const üyeler zaten sınıfa aittir. Yani ayrıca static yazmazsın.  Product.CategoryName ile ulaşılır product1.categoryname yazılmaz
    public readonly string dateOfPurchase;  // readonly değeri sadece tanımlanırken veya constructor içinde atanabilir; sonradan değiştirilemez demek Her nesnenin readonly değeri farklı olabilir.

    // constructor
    public Product()
    {
        dateOfPurchase = System.DateTime.Now.ToShortDateString();  // güncel zamanı veriyor  ve bunu yazarken product1  product2 gibi yazıcaz classdan yazmicaz çünkü static değil her nesneye ayrı ait

    }
    // readonly field: Değer tanımlandığı yerde veya constructor içinde atanabilir. Normal method içinde, aynı class'ta olsa bile yeniden atanamaz. Nesne oluşturulduktan sonra sadece okunabilir.

    public void Method()
    {
        TotalNoProducts = 0;    // static üyeye aynı class’ın içinden iki farklı şekilde erişilebildiğini gösteriyor
        Product.TotalNoProducts = 0;
        // Normal method (void Method() gibi)  Şunlara erişebilir:  static olmayan field ✅  static field ✅  Product yada product1 demeden 
        // Static method  Şunlara doğrudan erişebilir:  static field ✅  Product demeden.   Ama şuna doğrudan erişemez:  static olmayan field ❌  buna product1.productid demesi lazım
        // bunlar aynı class içinde geçerli tabikide yoksa yazmak lazım her türlü 
        System.Console.WriteLine(CategoryName);  // Product olmadan yazabildik mesela çünkü aynı classın içinde 
        
    }


}
