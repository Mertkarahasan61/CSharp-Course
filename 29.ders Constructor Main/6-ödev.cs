using _29.ders_Constructor;
namespace _29.ders_Constructor_Main
{
    public class _6_ödev
    {
        static void Main()
        {
            Question q1= new Question();
            Question q2= new Question("Soru:Türkiye'nin başkenti nedir?");
            Question q3 = new Question("Soru: Türkiye'nin başkenti nedir?","\nA: İstanbul","\nB: Ankara","\nC: İzmir","\nD: Antalya\n",'B');
            Question q4 = new Question("Soru: Fransa'nın başkenti nedir?")
            {
                optionA = "İstanbul",
                optionB = "Ankara",
                optionC = "izmir",
                optionD = "Antalya"
            };


            Console.WriteLine(q4.AreOptionsValid());
            

        }
    }
}
