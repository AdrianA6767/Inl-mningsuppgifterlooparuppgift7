using System;


namespace Inlämningsuppgifterlooparuppgift7
{
     class Program
    {
        static void Main(string[] args)
        {
            int tal = 0;

            while (tal >= 0)
            {
                Console.Write("Skriv in ett positivt tal (eller ett negativt tal för att avsluta): ");
                tal = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Du skrev ett negativt tal. Programmet avslutas.");

        }
    }
}
