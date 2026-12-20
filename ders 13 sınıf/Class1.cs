using System.Diagnostics.Contracts;

namespace ders_13_sınıf
{
    public class Employee
    {
        public int EmpID;
        public string EmpName;

        public double SalaryPerHour;

        public int NoOfWorkingHours;

        public double NetSalary;

        public static string OrganizationName;

        public const string TypeOfEmployee= "Contract Based";

        public readonly string DepartmentName;

        public Employee()
        {
            DepartmentName = "Finance Department";
        }








    }
}
