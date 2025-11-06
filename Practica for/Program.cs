using System;

namespace practica_for_arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] nombres = null;
            bool continuar = true;
            while (continuar)
            {

                Console.WriteLine("¿Qué desea hacer?");
                Console.WriteLine("1 - Ingresar nombres");
                Console.WriteLine("2 - Buscar un nombre");
                Console.WriteLine("3 - Ver todos los nombres");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("¿Cuántos nombres deseas ingresar?");
                        int cantidad;

                        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                        {
                            Console.WriteLine("Por favor ingresa un número válido mayor que 0:");
                        }

                        nombres = new string[cantidad];

                        for (int i = 0; i < cantidad; i++)
                        {
                            Console.WriteLine($"Ingrese el nombre #{i + 1}:");
                            nombres[i] = Console.ReadLine();
                            Console.Clear();
                        }

                        Console.WriteLine("Nombres guardados correctamente.");
                        break;

                    case "2":
                        if (nombres == null)
                        {
                            Console.WriteLine("Primero debes ingresar los nombres (opción 1).");
                            break;
                        }

                        Console.WriteLine("Ingrese el nombre que desea buscar:");
                        string buscar = Console.ReadLine();

                        bool encontrado = false;

                        for (int i = 0; i < nombres.Length; i++)
                        {
                            if (nombres[i].Equals(buscar, StringComparison.OrdinalIgnoreCase))
                            {
                                encontrado = true;
                                break;
                            }
                        }

                        if (encontrado)
                            Console.WriteLine($"El nombre '{buscar}' fue encontrado.");
                        else
                            Console.WriteLine($"El nombre '{buscar}' no fue encontrado.");
                        break;

                    case "3":
                        if (nombres == null)
                        {
                            Console.WriteLine("Primero debes ingresar los nombres (opción 1).");
                            break;
                        }

                        Console.WriteLine("Los nombres ingresados son:");
                        for (int i = 0; i < nombres.Length; i++)
                        {
                            Console.WriteLine($"- {nombres[i]}");
                        }
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("Presiona ENTER para volver al menú...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
            
        }
    }
}
