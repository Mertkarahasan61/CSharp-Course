namespace _10.ders  // sınıf projesini   ana projeye bağladık ana projeden referans alarak buraya ulaşabiliyoruz
{  // Customer'ın nasıl bir şey olduğunu tanımlar
    public class Customer  // internalde  Customer sınıfını sadece aynı proje / assembly içinden kullanabilirsin. Publicte Customer sınıfını başka projeler de kullanabilir.

    {
        public int customerId;
        public string customerName;

    }
}
