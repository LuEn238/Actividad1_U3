using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Función que obtiene la cantidad validada
        int cantidad = ObtenerCantidad();

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Captura de datos
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nPersona #{i + 1}");

            // Validar nombre
            string nombre;
            while (true)
            {
                Console.Write("Ingrese el nombre: ");
                nombre = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(nombre))
                    break;
                else
                    Console.WriteLine("El nombre no puede estar vacío.");
            }

            // Validar edad
            int edad;
            while (true)
            {
                Console.Write("Ingrese la edad: ");
                string entradaEdad = Console.ReadLine();

                if (int.TryParse(entradaEdad, out edad) && edad >= 0)
                    break;
                else
                    Console.WriteLine("Edad inválida.");
            }

            nombres.Add(nombre);
            edades.Add(edad);
        }

        Console.WriteLine("\n----------------------------------");

        // Caso especial
        if (cantidad == 1)
        {
            Console.WriteLine("Registro individual:");
            Console.WriteLine($"Nombre: {nombres[0]}");
            Console.WriteLine($"Edad: {edades[0]}");

            if (EsMayorEdad(edades[0]))
                Console.WriteLine("Es MAYOR de edad.");
            else
                Console.WriteLine("Es MENOR de edad.");
        }
        else
        {
            Console.WriteLine("\nLista general:");
            MostrarLista(nombres, edades);

            // Clasificación
            List<string> mayores = new List<string>();
            List<int> edadesMayores = new List<int>();

            List<string> menores = new List<string>();
            List<int> edadesMenores = new List<int>();

            for (int i = 0; i < nombres.Count; i++)
            {
                if (EsMayorEdad(edades[i]))
                {
                    mayores.Add(nombres[i]);
                    edadesMayores.Add(edades[i]);
                }
                else
                {
                    menores.Add(nombres[i]);
                    edadesMenores.Add(edades[i]);
                }
            }

            if (mayores.Count > 0)
            {
                Console.WriteLine("\nPersonas MAYORES de edad:");
                MostrarLista(mayores, edadesMayores);
            }

            if (menores.Count > 0)
            {
                Console.WriteLine("\nPersonas MENORES de edad:");
                MostrarLista(menores, edadesMenores);
            }
        }

        Console.WriteLine("\nPrograma finalizado.");
        Console.ReadKey();
    }

    // ---------- FUNCION 1 ----------
    // Retorna la cantidad validada
    static int ObtenerCantidad()
    {
        int cantidad;

        while (true)
        {
            Console.Write("Ingrese la cantidad de personas: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out cantidad) && cantidad >= 1)
                return cantidad;
            else
                Console.WriteLine("Número inválido.");
        }
    }

    // ---------- FUNCION 2 ----------
    // Retorna true si es mayor de edad
    static bool EsMayorEdad(int edad)
    {
        return edad >= 18;
    }

    // ---------- PROCEDIMIENTO ----------
    // Solo muestra datos (no retorna nada)
    static void MostrarLista(List<string> nombres, List<int> edades)
    {
        for (int i = 0; i < nombres.Count; i++)
        {
            Console.WriteLine($"{nombres[i]} - {edades[i]} años");
        }
    }
}
