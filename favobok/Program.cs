using System;
namespace favobok
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vad är din favoritbok?");
            string bok = Console.ReadLine();
            Console.WriteLine("Din favoritbok är: " + bok);
        }
    }   
}