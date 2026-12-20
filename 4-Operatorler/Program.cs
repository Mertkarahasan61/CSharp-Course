class Sample
{

    static void Main()
    {   // decimal, ondalıklı sayıları ve int değerleri tutabilen bir veri tipidir.  decimal → özellikle para ve hassas ondalıklı hesaplamalar 
        decimal a = 10M;  // decimal bir veri tipi, M ise yazdığın sayının decimal olduğunu C#'a söyleyen işaret. ondalık değerlerde decimal olduğunu göstermek için M kullanmak zorundayız int değerlerde decimal olduğu anlaşılıyo M ye gerek yok 
        decimal b = 3M;   // decimal a = 10.5M; olmak zorunda  decimal a = 10; zorunda değil 
        decimal c = a + b;
        decimal d = a - b;
        decimal e = a * b;
        decimal f = a / b;
        decimal g= a % b;  // bolumunden kalan 

        System.Console.WriteLine(a); // 10    decimal küsürlü sayı tutabilen bir veri tipidir; ama sayı tam çıkıyorsa ekrana zorla .0 yazmaz.
        System.Console.WriteLine(b); // 3
        System.Console.WriteLine(c);  // 13
        System.Console.WriteLine(d);  // 7 
        System.Console.WriteLine(e);   // 30
        System.Console.WriteLine(f);    // 3.333333
        System.Console.WriteLine(g);   // 1  
        System.Console.WriteLine();
        System.Console.WriteLine("Ekleme Çıkarma Çarpma Bölme");
        a += 20M;
        System.Console.WriteLine(a); // 30
        a -= 20M;
        System.Console.WriteLine(a); // 10
        a *= 20M;
        System.Console.WriteLine(a); // 200
        a /= 20M;
        System.Console.WriteLine(a); // 10
        a %= 20M;
        System.Console.WriteLine(a);  // 10

        System.Console.WriteLine();
        a = 10;
        System.Console.WriteLine(++a);  // önce ekledi sonra eşitledi 11 
        System.Console.WriteLine(a++);   // once yazdırdı sonra ekledi 11 hala
        System.Console.WriteLine(a);  // şimdi 12 
        System.Console.WriteLine(--a); // 11
        System.Console.WriteLine(a--);  // önce yazdırdı sonra çıkardı hala 11 
        System.Console.WriteLine(a);    // 10

        System.Console.WriteLine();
        System.Console.WriteLine("Karsılastırma operatorleri");
        bool b1=a== 10;  // Burada sağ tarafı önce düşün:  a == 10  Eğer a = 10 ise sonuç:  true  olur.  Sonra bu true değeri b1 değişkenine atanır bool b1 = true;
        System.Console.WriteLine(b1);  // true

        bool b2 = a != 10;  // false 
        System.Console.WriteLine(b2);
        bool b3 = a <= 10;
        System.Console.WriteLine(b3);  // true 


        System.Console.WriteLine();

        System.Console.WriteLine("Logical Operatorler");
        bool b7 = a == 10 & b == 10;  // Buradaki & iki tarafı da her zaman çalıştırır / kontrol eder.
        System.Console.WriteLine(b7); // false
        bool b8 = a == 10 && b == 10;  // Buradaki && ise ilk taraf false çıkarsa ikinci tarafa hiç bakmaz.
        System.Console.WriteLine(b8);
        bool b9 = a == 10 | b == 10;
        System.Console.WriteLine(b9);

        bool b10 = a == 10 || b == 10;
        System.Console.WriteLine(b10);

        bool b12=a==10 ^ b == 10;  // XOR denir  İki koşuldan sadece biri doğruysa true olur. İkisi de aynıysa false olur.
        System.Console.WriteLine(b12);  // true   



        System.Console.WriteLine();
        System.Console.WriteLine("Birleştirici operator");

        string name = "Mert";
        int age = 20;
        string message = "Hey " + name + " your age is " + age;
        System.Console.WriteLine(message);  // Hey Mert your age is 20 çıktı

        System.Console.WriteLine();
        System.Console.WriteLine("ternary operator");
        string title = (age < 13) ? "Child" : (age >= 13 && age <= 19) ? "TeenAgeer" : "Old";  // önemli 
        System.Console.WriteLine(title);

        double PI = 3.14159;
        double radius = 5;
        double sayi = PI * radius * radius;
        System.Console.WriteLine(sayi);


        double inches = 7;
        double feet = 5;
        double cevap = ((feet * 12) + inches)*2.54;
        System.Console.WriteLine(cevap);


        int sayi3 = 1200;

        if (sayi3 < 500)
        {
            sayi3 = 1000;
        }
        else if (sayi3 % 1000 >= 500)
        {
            sayi3 = sayi3 - (sayi3 % 1000) + 1000;
        }
        else
        {
            sayi3 = sayi3 - (sayi3 % 1000);
        }

        System.Console.WriteLine(sayi3);



        int saniye = 100000;

        int yil = saniye / (365 * 24 * 60 * 60);
        saniye = saniye % (365 * 24 * 60 * 60);

        int gun = saniye / (24 * 60 * 60);
        saniye = saniye % (24 * 60 * 60);

        int saat = saniye / (60 * 60);
        saniye = saniye % (60 * 60);

        int dakika = saniye / 60;
        saniye = saniye % 60;

        System.Console.WriteLine(yil);
        System.Console.WriteLine(gun);
        System.Console.WriteLine(saat);
        System.Console.WriteLine(dakika);
        System.Console.WriteLine(saniye);



    }

}
