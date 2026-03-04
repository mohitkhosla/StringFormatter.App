using System;

namespace StringFormatter.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] teams = { "Collingwood", "Carlton", "Essendon", "Geelong", "St Kilda", "Richmond" };
            string result = StringFormatter.ToCommaSeparatedList(teams, "'");

            Console.WriteLine("AFL Teams:");
            Console.WriteLine(result);
        }
    }
}
