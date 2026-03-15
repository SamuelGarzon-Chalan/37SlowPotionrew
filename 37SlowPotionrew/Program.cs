using System;
using System.Threading.Tasks;

class Program
{
    static async Task BrewPotion()
    {
        Console.WriteLine("Starting potion brew...");

        await Task.Delay(3000); // Wait 3 seconds

        Console.WriteLine("Potion finished!");
    }

    static async Task Main(string[] args)
    {
        Console.WriteLine("Preparing ingredients...");

        await BrewPotion();

        Console.WriteLine("Potion ready to use! yei ");
    }
}