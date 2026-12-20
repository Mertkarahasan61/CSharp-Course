using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Manager6 : Employee4  
    { // field         



        private string _departmentName;

        // constructor child class
        public Manager6(int empId, string empName, string location, string departmentName) : base(empId, empName, location)
        {
            _departmentName = departmentName;
        }


        public sealed override string GetHealthInsuranceAmount()    // buraya sealed ekledik böylelikle method tarafında override edilmiş bir methodun artık daha alt child class’larda tekrar override edilmesini engellemek için kullanılır.
        {                                                           // yani bu classın childi olursa bu methodun aynısından yazamaz 

            System.Console.WriteLine(base.GetHealthInsuranceAmount());
            return "Healt Insurance Amount is Manager " + 1500;

        }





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
    public class BranchManager3 : Manager6
    {
        public BranchManager3(int empId, string empName, string location, string departmentName) : base(empId, empName, location,departmentName) // constructor 4 eleman istiyo Manager6 da  o yüzden departmentNamede ekledik
        { // Zaten gerek de yok. Çünkü: parametreye departmentName ekledik baseye çıkıp aticak zaten 
          // _departmentName = departmentName; _departmentName private olarak kayıtlı çağıramayız 
        }   // Constructor miras alınmaz. Ama child nesnesi oluşturulurken parent constructor mutlaka çalışır. Parent’ın boş constructor’ı varsa C# bunu otomatik yapabilir; sadece parametreli constructor varsa child’ın gerekli değerleri base(...) ile göndermesi gerekir.


        public override string GetHealthInsuranceAmount()  // bak olmuyo 
        {       

            return "Healt Insurance Amount is Manager " + 1500;
        }
    }
    
}
