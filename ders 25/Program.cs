class Sample
{
    public double Factorial(int number)
    {
        if (number == 0)
        {
            return 1;
        }

        else
        {
            return number* Factorial(number-1); // mesela 3 geldi  önce 3*factorial(2)
        }                                          // sonra 3*2*factorial(1)
                                                    // sonra 3*2*1*factorial(0)
                                                    //sonra 3*2*1*1
    }
}

class Program
{
    static void Main()
    {
        Sample s=new Sample();
        System.Console.WriteLine(s.Factorial(3));
    
    }
}