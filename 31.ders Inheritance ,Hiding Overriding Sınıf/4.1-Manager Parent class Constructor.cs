using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Manager2 : Employee1  // burada constructor yazmazsak kırmızı gözüküyo çünkü  parent class’a parametreli constructor eklediğin için Manager1 artık parent constructor’ı otomatik çağıramıyor.
    { // field          // artık şunun gibi boş constructor yok:  public Employee()   normalde otomatik görünmeyen constructor vardır hatırla
                                                    //                            {
                                                                       //            }
        
        
        private string _departmentName;

        // constructor child class
        public Manager2(int empId,string empName,string location,string departmentName):base(empId,empName,location) // base diyoki Manager2’ye gelen empId, empName, location değerlerini parent constructor’parametrelerine  gönder.”  child constructorda  parametreler aynı olmak zorunda  ama parentteki constructordaki parametrelerle aynı olmak zorunda değil
        {                                                                 // base(...) içine yazdığın şeylerin child constructor içinde geçerli bir değer/değişken/parametre olması gerekir. İsimlerin parent constructor ile aynı olması gerekmez.
            _departmentName = departmentName;   // boylelikle aynı değerleri alıyo parentle child 
        }

        // property
        public string DepartmentName
        {
            set
            {
                _departmentName = value;
            }
            get
            {
                return _departmentName;
            }

        }

        // method 

        public long GetTotalSalesOfTheYear()  
        {
            return 10000;
        }
    }
}
/*
 * Manager2 mgr = new Manager2(101, "Mert", "Trabzon", "Yazılım");  çalışınca akış şöyle olur:
 * 
 * Manager2 oluşturuluyor
↓
empId = 101
empName = "Mert"
location = "Trabzon"
departmentName = "Yazılım"
↓
base(empId, empName, location)
↓
Employee1 constructor
↓
_empID = 101
_empName = "Mert"
_location = "Trabzon"
↓
Manager2 constructor'a geri dönülür
↓
_departmentName = "Yazılım"
 * 
 * 
 * 
 * Sonuçta mgr nesnesinde şunların hepsi olur:
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * */