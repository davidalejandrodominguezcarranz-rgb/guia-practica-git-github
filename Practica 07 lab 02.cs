using System;

class Programan
{
    static void Main(string[] args)
    {
        Lab02();
    }

    static void Lab02()
    {
        int opcion = 0;

        while (opcion != 5)
        {
            Console.WriteLine("\n=== Menú de Operaciones ===");
            Console.WriteLine("1) Sumar");
            Console.WriteLine("2) Restar");
            Console.WriteLine("3) Multiplicar");
            Console.WriteLine("4) Dividir");
            Console.WriteLine("5) Salir");
            Console.Write("Seleccione una opción (1-5): ");

            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
                continue;
            }

            if (opcion >= 1 && opcion <= 4)
            {
                Console.Write("Ingrese el primer número: ");
                int numero1 = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el segundo número: ");
                int numero2 = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine($"Resultado: {numero1 + numero2}");
                        break;
                    case 2:
                        Console.WriteLine($"Resultado: {numero1 - numero2}");
                        break;
                    case 3:
                        Console.WriteLine($"Resultado: {numero1 * numero2}");
                        break;
                    case 4:
                        if (numero2 != 0)
                        {
                            Console.WriteLine($"Resultado: {(double)numero1 / numero2}");
                        }
                        else
                        {
                            Console.WriteLine("No se puede dividir entre cero.");
                        }
                        break;
                }
            }
            else if (opcion == 5)
            {
                Console.WriteLine("Saliendo del programa...");
            }
            else
            {
                Console.WriteLine("Opción inválida. Intente nuevamente.");
            }
        }
    }
}
