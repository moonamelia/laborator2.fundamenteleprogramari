using System;
class Program
{
    static void Main()
    {
        Console.Write("Introdu baza sursa (b1) intre 2 si 16: ");
        int b1 = int.Parse(Console.ReadLine());

        Console.Write("Introdu baza tinta (b2) intre 2 si 16: ");
        int b2 = int.Parse(Console.ReadLine());

        Console.Write($"Introdu un numar in baza {b1}: ");
        string inputNumber = Console.ReadLine();

        int decimalValue = Convert.ToInt32(inputNumber, b1);

        string outputNumber = Convert.ToString(decimalValue, b2).ToUpper();

        Console.WriteLine($"Numarul in baza {b2}: {outputNumber}");
    }
}
