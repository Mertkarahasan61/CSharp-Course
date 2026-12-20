using _10.ders;   // _10.ders namespace'indeki türleri burada kullanacağım."  // Customer'dan gerçek nesneler oluşturur 
public class Sample
{
    static void Main()
    {
        Customer c1,c2;  // customerin referans değişkenleridir   "Bunlar ileride Customer nesnelerini gösterebilir dedirtiyoruz
        c1 =new Customer();  // customerId=0 ve customername=Null değerindedir  nesne 1 bu  new Customer()= Customer sınıfından yeni bir gerçek nesne oluştur. demektir 
        c2 =new Customer();  // customerId=0 ve customername=Null değerindedir  nesne 2 bu   bunlar object bu arada
    }   // c1 ve c2 aynı Customer değil.  İki ayrı nesne oluşturdun çünkü iki kez: new Customer() çalıştırdık 
}
