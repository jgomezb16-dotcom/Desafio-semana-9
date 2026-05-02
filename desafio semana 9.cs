using System;
using System.Text.RegularExpressions;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingresa el texto:");
        string texto = Console.ReadLine();

        string patron = @"[\w\.\-]+@[\w\.]+\.com";
        MatchCollection correos = Regex.Matches(texto, patron);

        if (correos.Count == 0)
        {
            Console.WriteLine("No se encontraron correos.");
        }
        else
        {
            Console.WriteLine("Correos encontrados:");
            foreach (Match correo in correos)
            {
                Console.WriteLine(correo.Value);
            }
        }
    }
}