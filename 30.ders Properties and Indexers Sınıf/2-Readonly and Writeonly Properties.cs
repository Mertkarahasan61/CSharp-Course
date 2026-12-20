using System;
using System.Collections.Generic;
using System.Text;

namespace _30.ders_Properties_and_Indexers_Sınıf
{
    public class Employee4
    {

        private int _empID;  
        private string _empName;

        private string _job;
        private static string _companyName;

        private double _salary; // şimdi ekledik

        private double _tax;  // şimdi ekledik
        
        // readonly properties
        public double Salary
        {
            get   // get değeri dışarı verir 
            {
                return _salary;  // mainde nesne oluşurken _salary değeri private kısmına atancak sonra biz bunu çağırcaz
            }

        }
        // constructor oluşturuyoruz  
        public Employee4()
        {
            this._salary = 1000; // değeri burda atadık
        }
        
        // writeonly property
        public double Tax
        {
            set
            {
                if(value >= 0 && value <= 100)
                {
                    _tax= value;
                }
            }
        }
        
        public int EmpId  
        {
            set
            {
                if (value > 100)
                {
                    _empID = value;
                }           
            }
            get
            {
                return _empID;   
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

        public string Job   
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

        
        public static string CompanyName  
        {
            set
            {
                if (value.Length <= 20)  
                {
                    _companyName = value;
                }
            }
            get
            {
                return _companyName;
            }
        }

        public double CalculateNetSalary()
        {
            double t = Salary - _tax;   // Salary return donduruyodu get sayesinde bi değer veriyodu  Tax setdi değer vermiyodu  sadece değer atıyo değiştiriyodu o yüzden _taxi alıcaz
            return t;                   // Salary'de get olduğu için değeri okuyabiliyoruz.
                                        // Tax write-only olduğu için Tax üzerinden değeri okuyamayız.
                                        // Ama aynı class'ın içinde olduğumuz için private _tax field'ını okuyabiliriz.
        }

    }
}





