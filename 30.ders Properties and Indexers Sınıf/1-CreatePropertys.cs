namespace _30.ders_Properties_and_Indexers_Sınıf
{
    public class Employee3
    {

        private int _empID;  // private yaptik 
        private string _empName;

        private string _job;
        private static string _companyName;

        public int EmpId  // EmpId() yapmadık çünkü bu method değil property. böyle yazılır
        {
            set
            {
                if (value > 100)
                {
                    _empID = value;
                }           // value: set’e dışarıdan gelen yeni değer parametre yazmadığımız için value diyoruz böyle algılanıyor
            }
            get
            {
                return _empID;   // get değeri çıkartır  set değeri değiştirir 
            }

        }
        // Instance Propertys
        public string EmpName   // gene properties yaptık 
        {
            set
            {
                _empName = value;
            }
            get
            {
                return _empName;
            }
        }

        public string Job   // gene properties yaptık 
        {
            set
            {
                _job = value;
            }
            get
            {
                return _job;
            }
        }

        // static property
        public static string CompanyName   // gene properties yaptık  statik ama
        {
            set
            {
                if (value.Length <= 20)  // 20den büyük olursa seti okumiyacak sete girecek ama ife giremicek 
                {
                    _companyName = value;
                }
            }
            get
            {
                return _companyName;
            }
        }



    }
}



/* Not 
 * instance property
    → instance field ✅
   → static field ✅

static property
→ static field ✅
→ instance field doğrudan ❌  

 
 
 Constructor
→ nesne oluşturulurken çalışır
→ başlangıç değerlerini verir
→ new Employee3(...) ile tetiklenir

Property
→ nesnenin verisine erişmek için kullanılır
→ get ile okur
→ set ile değiştirir
→ nesne oluşturulduktan sonra da istediğin zaman kullanılabilir
 
 
 
 Mesela:

Employee3 emp1 = new Employee3(101, "Mert");

Constructor sayesinde:

_empID = 101
_empName = "Mert"

oldu.

Sonra:

emp1.EmpName = "Berkay";

dediğinde property’nin set kısmı çalışır ve:

_empName = "Berkay"

olur.

Kısacası:

Constructor = ilk kurulum. Property = sonradan kontrollü okuma/değiştirme.
 
 
 
 
 
 
 
 
 
 
 
 
 */