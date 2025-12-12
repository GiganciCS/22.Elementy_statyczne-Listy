using gra;
using System.Collections.Generic;
namespace zadanie1;

class Program
{
    static void Main(string[] args)
    {
        List<Gra> gry = new List<Gra>();

        Gra minecraft = new Gra("Minecraft", 100M);
        Gra fortnite = new Gra("Fortnite", 0M);
        Gra cyberpunk = new Gra("Cyberpunk", 300M);

        gry.Add(minecraft);
        gry.Add(fortnite);
        gry.Add(cyberpunk);

        foreach (Gra gra in gry)
        {
            Console.WriteLine(gra);
        }

        Console.ReadKey();
    }
}
