using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    public class Manager:Employee // employee classının public kısımlarına sahip olabiliyor tanımlamadan 
    { // field
        private string _departmentName;  // ayrıca bizde kendi özelliklerini ekledik 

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

        public long GetTotalSalesOfTheYear()  // long, int gibi tam sayı türüdür ama çok daha büyük sayıları tutabilir. long burada methodun geri döndüreceği sayının veri tipi.
        {
            return 10000;
        }
    }
}
