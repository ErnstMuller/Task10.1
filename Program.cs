using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("Таблица перевода лошадиных сил в киловатты");
        Console.WriteLine("Л.с.\tкВт");
        Console.WriteLine("----------------");

        for (int hp = 50; hp <= 250; hp += 5)
        {
            double kw = hp * 1.35962;
            Console.WriteLine($"{hp}\t{kw:F2}");
        }
    }
}