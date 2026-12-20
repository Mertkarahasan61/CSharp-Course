using System.Reflection;

class Student
{
    public void DisplayMarks(int marks1, int marks2, int marks3)
    {

        double avgmarks = getAverageMarks(marks1,marks2,marks3);   // fonksiyonu çağırırken parametre ekledik marks değerlerini aldık
        System.Console.WriteLine("Marks1: " + marks1);
        System.Console.WriteLine("Marks2: " + marks2);
        System.Console.WriteLine("Marks3: " + marks3);
        System.Console.WriteLine("Average: " + avgmarks);

        // local fonksiyon
        static double getAverageMarks(int marks1,int marks2,int marks3)  // static yaptık  parametre ekledik
        {
            
            double avg;
            avg = (double)(marks1 + marks2 + marks3) / 3; // normalde GetAverageMarks() kendi parametresi olmamasına rağmen dışarıdaki:  marks1  marks2 marks3  değerlerini kullanabiliyor.
                                                          // Ama local functionı static yaparsan: marks1 marks2 marks3 kullanılamaz  çünkü static local function dış methodun durumuna bağlanmaz.
            return avg;                                   // Bu yüzden değerleri parametreyle göndermen gerekir:
        }                                                // Bu küçük fonksiyon dışarıdaki local değişkenlere veya nesneye bağlı değil. Sadece kendisine verilen değerlerle çalışacak.” buda kodun bağımlılığını azaltcak

    }
}
//  Class içindeki static method:  belirli bir nesneye ait değildir  class üzerinden çağrılır  Student.Test()
// Local function'daki static: belirli bir nesneye / dış local değişkenlere bağlanmaz  AMA class'ın üyesi olmaz  sadece bulunduğu methodun içinde çağrılır


class Program
{
    static void Main()  
    {
        Student s = new Student();
        s.DisplayMarks(80, 45, 71);
    }
}
