using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    using System;
    using System.Collections.Generic;
    using System.Text;

        public class Manager : Employee
        { // field         



            private string _departmentName;

            // constructor child class
            public Manager(int empId, string empName, string location, string departmentName) : base(empId, empName, location)
            {
                _departmentName = departmentName;
            }


            public override  string GetHealthInsuranceAmount()   // override ettik parentteki boş gövdeyi burda oluşturduk  Manager mgr = new Manager(); // ✅ ile ulaşabiliriz  ama Employee emp = new Employee(); olmaz
        {                                                                                   // Employee emp = new Manager(); de olur 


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
        

    }


