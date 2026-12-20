// C#’ta Parameter modifier’ları nelerdir?
// Parameter modifier, metoda gönderilen parametrenin nasıl davranacağını belirler.

/* ref    → mevcut değişkeni referansla gönder, method değiştirebilir
out    → method bu değişkene değer vermek zorunda
in     → referansla gönder ama method değiştiremez
params → istediğin kadar aynı türden değer gönderebilirsin  */

/* 
 What is the syntax for ref return in C#?
Ref return, methodun değerin kopyasını değil değişkenin referansını döndürmesini sağlar.
public ref int GetGrade()  normalde parametrenin içine ref yazardık
{
    return ref grade;
}
ref int g = ref student.GetGrade();  grade değişirse g de yeni değeri görür. aynı şekilde tam terside

// What are default arguments in C#? Default argument, metoda parametre gönderilmezse kullanılacak varsayılan değerdir.

/*   public void CalculateTax(double percentage = 4.5)
{
}

Çağırırsan:  CalculateTax();  percentage otomatik 4.5 olur. 

// What are named arguments in C#? Named argument, method çağrılırken değerin hangi parametreye ait olduğunu ismiyle belirtmektir. 
CalculateTax(cost: 50000, percentage: 7.4);
Named argument kullanınca bazen sıralama konusunda da daha esnek olursun:
CalculateTax(percentage: 7.4, cost: 50000);
Parametre isimleri doğru olduğu sürece C# hangi değerin nereye gideceğini bilir.


What is the this keyword in C#?  this, şu anda methodu çalıştıran mevcut nesneyi temsil eder.

class Product
{
    private int productID;

    public void SetProductID(int productID)
    {
        this.productID = productID;
    }
} Burada:  this.productID  nesnenin field’ıdır.  Sağdaki:  productID  ise parametredir.

En sık iki yerde görürsün:  Field ile parametre aynı isimdeyse:  Ayrıca mevcut nesnenin methodunu açıkça çağırmak için:  this.PrintGrade();  Ama çoğu zaman şunu yazman da yeterlidir: PrintGrade(); 
































 