using System;

namespace Task1
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter Lilly's age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter price of washing machine: ");
            double washingPrice = double.Parse(Console.ReadLine());

            Console.Write("Enter price of one toy: ");
            double toyPrice = double.Parse(Console.ReadLine());

            CalculateMoney(age, washingPrice, toyPrice);
        }

        static void CalculateMoney(int age, double washingPrice, double toyPrice)
        {
            int toyCount = 0;
            double moneySaved = 0;
            double evenMoney = 10;

            for (int i = 1; i <= age; i++)
            {
                if (i % 2 == 0)   // even bd
                {
                    moneySaved += evenMoney;
                    moneySaved -= 1;      // brother takes 1$
                    evenMoney += 10;      // increase money for next even bd 
                }
                else   // odd bd
                {
                    toyCount++;
                }
            }

                moneySaved += toyCount * toyPrice;

                Console.WriteLine("Total money saved: " + moneySaved);

            if (moneySaved >= washingPrice)
            {
                Console.WriteLine("Yes! She can buy the washing machine.");
                Console.WriteLine("Money left: " + (moneySaved - washingPrice));
            }
            else
            {
                Console.WriteLine("No! She cannot buy the washing machine.");
                Console.WriteLine("Money needed: " + (washingPrice - moneySaved));
            }
        }
    }
}