class Sample {   

   static void Main()  // void Mainin bir şey döndürmemesini sağlıyor   Main() bir konsol uygulamasının başlangıç noktasıdır.
    {                // static de Bu metodu kullanmak için Sample nesnesi oluşturmana gerek yok. Doğrudan sınıf üzerinden kullanılabilir.

        System.Console.WriteLine("Hello");
        System.Console.ReadKey();   // system içinde console diye tanımlanmış bir sınıf bulunmaktadır  bu sınıf içinde de önceden tanımlanmış bir static yöntem  var
                                    // tuşa basınca kapatmanı sağlıyor ama zaten o var bunu yazmana gerek yok 
                                    // console sınıfı tüm üyeleri statik üyeler olarak içeren statik bir sınıftır
    }


}
