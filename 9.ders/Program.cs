class Program
{
    static void Main()
    {
        System.Console.WriteLine("**********************bank***********************");
        System.Console.WriteLine("::Login PAGE::");

        string? username = null;
        string? password = null;

        System.Console.WriteLine("Username: ");
        username = System.Console.ReadLine(); // burada klavyeden usarnameye değer atadık  Sen bunu string değişkenine atıyorsun ama ReadLine teorik olarak null döndürebilir." o yüzden ilk başta atarken null değeri aticaz

        if (username != "")   // isim boş değilse passwordu girin anlamında ama boşluğa bassa çalışır bu direkt entere bastığı koşulda çalışmaz
        {
            System.Console.WriteLine("Password: ");
            password = System.Console.ReadLine();
        }

        if (username == "Mert" && password == "123")
        {
            int mainmenuchoice = -1;  // intlere null değeri verilmez Çünkü int mutlaka bir sayı tutar.

            do
            {
                System.Console.WriteLine("admin paneli");
                System.Console.WriteLine("1.Customers");
                System.Console.WriteLine("2.Account");
                System.Console.WriteLine("3.Funds Transfer");
                System.Console.WriteLine("4.Funds Transfer Statement");
                System.Console.WriteLine("5.Account Statement");
                System.Console.WriteLine("0. exit");

                System.Console.WriteLine("Sayi girin");

                mainmenuchoice = int.Parse(System.Console.ReadLine());   // stringi inte çevirdik 

                switch (mainmenuchoice)
                {
                    case 1:CustomersMenu();
                        break;

                    case 2:
                        break;

                    case 3:
                        break;

                    case 4:
                        break;

                    case 5:
                        break;
                }

            } while (mainmenuchoice != 0);
        }

        System.Console.WriteLine("Teşekkürler");
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    }
    static void CustomersMenu()
    {
        int customermenuchoice = -1;
        do
        {
            System.Console.WriteLine("\n:::Customers Menu:::");
            System.Console.WriteLine("\n:1.Add Customer");
            System.Console.WriteLine("\n:2.Delete");
            System.Console.WriteLine("\n:3.Uptade:");
            System.Console.WriteLine("\n:4.View:::");
            System.Console.WriteLine("\n:5.Back");



            System.Console.WriteLine("Bir sayi girin");
            customermenuchoice=System.Convert.ToInt32(System.Console.ReadLine());
        }while(customermenuchoice != 0);




        }
    }
