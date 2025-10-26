using System;

namespace Test
{

    class Program
    {
        static void Main(string[] args)
        {
            int num;

            num = int.Parse(Console.ReadLine());

            if(num % 2 == 0)
            {
                Console.WriteLine(num +" Ваше число чётное! " );

            }
            else
            {
                Console.WriteLine(num + " Ваше число нечётное! " );
            }
        }
    }
}