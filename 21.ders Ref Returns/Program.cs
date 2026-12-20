class Student
{
    public int grade = 2;

    public void PrintGrade()  // eğer buda static olsaydı gradeyi direkt rahat kullanamazdık çünkü classa ait  nesne oluşturarak erişirdik
    {
        System.Console.WriteLine("Grade: " + grade);
    }

    public ref int DoWork() 
    {
        return ref grade;
    
    }

}

class Program
{
    static void Main()
    {
        Student s=new Student(); // object oluşturduk 
        s.PrintGrade();  // artık s ile PrintGradeye ulaşabiliriz ve 2 yazdırılır 
        ref int g=ref s.DoWork();  // bunlar burada aynı referansa bağlanıyo yani g ne olursa returndaki değişkende o olcak  aynı şekilde grade de değişirse g de değişir
        System.Console.WriteLine(g); // 2 cikar
        g = 5;
        System.Console.WriteLine(g); // 5 cikar
        s.PrintGrade(); // 5 cikar
    }
        
}