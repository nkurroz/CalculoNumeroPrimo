using System;

class Program
{
    static void Main()
    {
        Console.BackgroundColor = ConsoleColor.Magenta;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Black;
        Console.WriteLine("¡CALCULADORA DE NÚMEROS PRIMOS :D!");
        Console.Write("Ingrese un número random: ");
        
        int numero = int.Parse(Console.ReadLine()!);
        
        bool primo = true;

        if (numero <= 1)
        {
            primo = false;
        }
        else
        {
            for (int i = 2; i * i <= numero; i++)
            {
            
                if (numero % i == 0)
                {
                    primo = false;
                    break;          
                }
            }
        }

        if (primo == true)
        {
            Console.WriteLine($"{numero} es un número primo.");
        }
        else
        {
            Console.WriteLine($"{numero} no es un número primo.");
        }
    }
}