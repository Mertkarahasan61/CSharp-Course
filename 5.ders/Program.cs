class Sample
{
    static void Main()
    {


        int puan = 85;
        char harf;
        if (puan >= 85)
        {
            harf ='O';

        }
        else if(puan >=60 &&puan<85)
        {
            harf = 'A';

        }
        else if (puan >= 50 && puan < 60)
        {
            harf = 'B';

        }
        else if (puan >= 35 && puan < 50)
        {
            harf = 'C';

        }
        else
        {
            harf = 'F';
        }

        System.Console.WriteLine(harf);












    }





}

