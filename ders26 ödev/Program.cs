// method nedir ?
// C#’ta method, belirli bir işi yapmak için yazdığımız ve gerektiğinde çağırıp çalıştırdığımız kod bloğudur.
/*  public void SayHello()
    {
    Console.WriteLine("Merhaba");
        }           */
// ne tür methodlar vardır ?
// 1. Instance method — normal method   Bir nesneye aittir. Çağırmak için nesne gerekir.
/* class Student
{
    public void PrintGrade()
    {
        Console.WriteLine("Grade");
    }
}  */
// Çağırma:  Student s = new Student();  s.PrintGrade();
// aynı class’taki başka bir normal methodun içinden çağırıyorsan tekrar nesne oluşturman gerekmez. Çünkü o method zaten bir nesne üzerinde çalışıyordur.
/* class Student
{
    public void Method1()
    {
        Method2(); // ✅ nesne oluşturmaya gerek yok
    }

    public void Method2()
    {
        Console.WriteLine("Çalıştı");
    }
}   */
// Ama aynı class’taki çağıran method static ise durum değişir: 

/* class Student
{
    public void Method2()
    {
        Console.WriteLine("Çalıştı");
    }

    public static void Method1()
    {
        // Method2(); // ❌ olmaz

        Student s = new Student();
        s.Method2(); // ✅
    }
} */   // Çünkü static Method1() belirli bir Student nesnesine bağlı değil.

// 2. Static method  Belirli bir nesneye bağlı değildir. Class üzerinden çağırılır. 
/* class Student
{
    public static void Hello()
    {
        Console.WriteLine("Hello");
    }
}  */  // Çağırma: Student.Hello();

//3.Parametre alan method  Dışarıdan veri alır:
/* public void SetGrade(int grade)
{
    Console.WriteLine(grade);
} */  // Çağırma: s.SetGrade(80)


// 4. Değer döndüren method  return ile sonuç döndürür:

/* public int GetGrade()
{
    return 80;
} */

// 5. Overloaded method

/*public void CalculateTax(double percentage)
{
}

public void CalculateTax(double cost, double percentage)
{
}
  */

// Çağırırken: CalculateTax(10);   birincisi,  CalculateTax(50000, 10);  ikincisi çalışır. 

// 6. Local function  Başka bir methodun içinde tanımlanan fonksiyondur. 

/* public void DisplayMarks()
{
    double GetAverage()
    {
        return 80;
    }

    Console.WriteLine(GetAverage());
} */























































