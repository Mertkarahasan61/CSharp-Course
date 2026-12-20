using System.ComponentModel.DataAnnotations;

class Student
{

    public void DisplaySubjects(params string[] subjectss)   // string s1,string s2,string s3,string s4 
    {                                                       // kaç tane değer geleceğini önceden tam bilmediğimizde, aynı türden istediğimiz kadar parametre göndermemizi sağlar.
        for(int i = 0; i <subjectss.Length;i++)
        {
            System.Console.WriteLine(subjectss[i]);  // sırayla yazdırıyoz

        }
        
        
    }
}

class Program
{
     static void Main()
    {
        Student s = new Student();
        s.DisplaySubjects("Theory", "Computer", "Discrete", "Digital");
    }
}