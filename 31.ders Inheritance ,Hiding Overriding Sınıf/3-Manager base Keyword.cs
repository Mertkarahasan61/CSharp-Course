using System;
using System.Collections.Generic;
using System.Text;



    namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
    {
        public class Manager1 : Employee 
        {  // field 
        private string _departmentName;  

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

        public string GetFullDepartmentName()
        {
            return DepartmentName + "at " + base.Location;  // buradaki kafa karıştıran nokta şu: base demek başka oluşturduğun Employee nesnesine git demek değil. mgr1 nesnesinin, Employee sınıfından miras aldığı Location üyesine ulaş. Location yazsaydımda aynı sonucu vercek program csde
        }           // Çünkü şu an Manager1 içinde ayrıca başka bir Location tanımlamadın. O yüzden basedir thisdir locationdur çok önemli değil üst sınıftan gelen bir değişken olduğu belli



    }
    }

/*
 * Fark şu durumda ortaya çıkar:

public class Employee
{
    public string Location = "Parent";
}

public class Manager1 : Employee
{
    public string Location = "Child";

    public void Test()
    {
        Console.WriteLine(this.Location);
        Console.WriteLine(base.Location);
    }
}
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * */ 