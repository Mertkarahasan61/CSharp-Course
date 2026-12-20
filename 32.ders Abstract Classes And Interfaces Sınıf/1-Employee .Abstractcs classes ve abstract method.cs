using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    
        public abstract class Employee  // abstract ekledik  en alta yazdım  özetle nesne oluşturulamaz  Employee emp = new Employee(); // ❌ olmaz  ama miras alınabilir ve miras alabilir 
    {
            // fields
            private int _empID;
            private string _empName;

            private string _location;

            // constructor
            public Employee(int empID, string empName, string location)
            {
                this._empID = empID;
                this._empName = empName;
                this._location = location;
            }

        //abstract method   şimdi ekledik
        public abstract string GetHealthInsuranceAmount(); //  abstract methodların gövdesi yoktur ; ile kapatırız  Normal, abstract olmayan child class bunu override etmek zorundadır.
                                                           // Abstract method, parent class’ta sadece tanımlanan ama gövdesi child class tarafından override edilerek yazılan methoddur.
                                                           // gövdesini child method yazıcak
        // properties 
        public int EmpID
            {
                get
                {
                    return _empID;
                }

                set
                {
                    _empID = value;
                }


            }

            public string EmpName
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
            public string Location
            {
                get
                {
                    return _location;
                }
                set
                {
                    _location = value;
                }


            }

        }
    }

/*Abstraction = Soyutlama. 
 * 
 * Bir şeyin gereksiz detaylarını saklayıp, dışarıya sadece kullanılması gereken kısmı göstermek.
 * 
 * 
 * abstract class, tek başına nesne üretmek için değil, başka class’lara temel olmak için kullanılır. nesne oluşturulamaz  ama miras alınabilir  miras alabilirde n
 * 
 * Mesela:

public abstract class Employee
{
    public string Name;

    public void ShowName()
    {
        Console.WriteLine(Name);
    }
}

Burada Employee abstract olduğu için:

Employee emp = new Employee(); // ❌ olmaz

Ama bundan miras alabilirsin:

public class Manager : Employee
{
}

ve:

Manager mgr = new Manager(); // ✅

yapabilirsin.


En önemli nokta şu: abstract class içinde normal üyeler de olabilir, abstract üyeler de olabilir.  ama abstract üye varsa class abstract olmak zorundadır

Abstract class doğrudan nesne üretilemeyen, inheritance için kullanılan class’tır. Normal üyeler ve abstract üyeler içerebilir. Abstract methodların gövdesi olmaz ve child class tarafından override edilmesi gerekir.

 İçinde abstract method olan class mutlaka abstract class olmalıdır.
 
 
 
 
 
 
 
 */