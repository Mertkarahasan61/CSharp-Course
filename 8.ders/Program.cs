class Program
{
    static void Main()
    {
        int i = 0;
        for (; i < 9; i++)  // başta atadık diye boş bırakmak zorundayız 
        {
            System.Console.WriteLine(i + " ");
        }


        for (int j = 10; j > 0; j--)
        {
            System.Console.Write(j + " ");

        }
        System.Console.WriteLine(" ");

        for (int a = 0; a < 10; a++)
        {
            System.Console.Write(a + " ");
            if (a == 3)
            {
                break;
            }
        }
        System.Console.WriteLine(" ");
        for (int b = 0; b < 10; b++)
        {
            if (b == 3)
            {
                continue;
            }
            System.Console.Write(b + "  ");

        }
        System.Console.WriteLine(" ");
        for (int c = 0; c <= 5; c++)
        {
            for (int d = 0; d <= 5; d++)
            {
                System.Console.Write(c + " ");

            }
            System.Console.WriteLine(" ");



        }
        int f = 1;
        System.Console.WriteLine("TR");
        System.Console.WriteLine("cc");
        mylabel:
        System.Console.WriteLine("az");
        System.Console.WriteLine("lk");
        System.Console.WriteLine("sv");
        f++;
        if (f < 5)
        {
            goto mylabel;

        }

        

        System.Console.WriteLine("Ta");
        System.Console.WriteLine("Ts");
        





    }
}