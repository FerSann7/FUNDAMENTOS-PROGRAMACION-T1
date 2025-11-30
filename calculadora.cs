using System;

class Program
{
    static void Main(string[] args)
    {
        double num1, num2;

        do
        {
            Console.WriteLine("Introduce el primer número (positivo):");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Introduce el segundo número (positivo):");
            num2 = Convert.ToDouble(Console.ReadLine());

        } while (num1 < 0 || num2 < 0);

        int opcion = -1;

        while (opcion != 5)
        {
            Console.WriteLine("\n--- CALCULADORA ---");
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación");
            Console.WriteLine("4. División");
            Console.WriteLine("5. Salir");
            Console.Write("Elige una opción: ");

            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Resultado: {num1 + num2}");
                    break;

                case 2:
                    Console.WriteLine($"Resultado: {num1 - num2}");
                    break;

                case 3:
                    Console.WriteLine($"Resultado: {num1 * num2}");
                    break;

                case 4:
                    if (num2 != 0)
                        Console.WriteLine($"Resultado: {num1 / num2}");
                    else
                        Console.WriteLine("No se puede dividir por cero.");
                    break;

                case 5:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }
}
