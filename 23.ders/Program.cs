class Student
{
    public void DisplayMarks(int marks1, int marks2, int marks3)
    {

        double avgmarks = getAverageMarks();
        System.Console.WriteLine("Marks1: " + marks1);
        System.Console.WriteLine("Marks2: " + marks2);
        System.Console.WriteLine("Marks3: " + marks3);
        System.Console.WriteLine("Average: " + avgmarks);

        // local fonksiyon
        double getAverageMarks()
        {
            // local değişken       local function, başka bir methodun içine yazılan methoddur.
            double avg;
           avg = (double)(marks1 + marks2 + marks3)/3;
            return avg;
        }
        // getAverageMarks() sadece DisplayMarks() methodunun içinde kullanılabilir.  Yani dışarıdan şunu yapamazsın:  Student s = new Student();   s.getAverageMarks(); // ❌  Çünkü getAverageMarks() Student class'ının bir methodu değil.   O sadece DisplayMarks()ın içinde yaşayan bir local function. o yüzden this de kullanılmaz
    }  // local function, içinde bulunduğu DisplayMarks() methodunun değişkenlerine ve parametrelerine erişebilir.
}     


class Program
{
    static void Main()  // main her zaman static olur kural gör bunu mantığı şuan anlayamadım 
    {
        Student s=new Student();
        s.DisplayMarks(80,45,71);
    }
}