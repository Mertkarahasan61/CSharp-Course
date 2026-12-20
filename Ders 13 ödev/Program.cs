using ders_13_sınıf;

class Sample
{
    static void Main()
    {
        string? buton;

        do
        {
            Employee employee = new Employee();

            employee.EmpID = 101;
            employee.EmpName = "Mert";
            employee.SalaryPerHour = 200;
            employee.NoOfWorkingHours = 160;

            employee.NetSalary =
                employee.SalaryPerHour * employee.NoOfWorkingHours;

            Employee.OrganizationName = "Harsha";

            System.Console.WriteLine(employee.EmpID);
            System.Console.WriteLine(employee.EmpName);
            System.Console.WriteLine(employee.SalaryPerHour);
            System.Console.WriteLine(employee.NoOfWorkingHours);
            System.Console.WriteLine(employee.NetSalary);
            System.Console.WriteLine(Employee.OrganizationName);
            System.Console.WriteLine(Employee.TypeOfEmployee);
            System.Console.WriteLine(employee.DepartmentName);

            System.Console.WriteLine(
                "Do you want to continue to next employee?"
            );

            buton = System.Console.ReadLine();

        } while (buton == "Yes");
    }
}