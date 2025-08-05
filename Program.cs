using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Gestion_de_Biblioteca
{
    class Program
    {

        static string[] Libros = {"Libro1" , "Libro2" , "Libro3" , "Libro4" , "Libro5"};
        static string[] Bibliotecas = { "Biblio1", "Biblio2", "Biblio3" };
        static int[,] Stock = new int[5, 3];

        struct LibroConStock
        {
            public string Nombre;
            public int StockTotal;
        }
        static void Main(string[] args)
        {
            MostrarMenu();
        }

        static void MostrarMenu()
        {
            int opcion;
            do
            {

                Console.Clear();
                Console.WriteLine("Ingrese la opcion que desea realizar: ");
                Console.WriteLine("1. Ingresar el Stock");
                Console.WriteLine("2. Mostrar libros con su Stock en cada biblioteca");
                Console.WriteLine("3. Mostrar que libro tiene mayor stock");
                Console.WriteLine("4. Transferir datos a una lista dinamica");
                Console.WriteLine("0. Salir del programa.");

                while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 0 || opcion > 5)
                {
                    Console.WriteLine("Opcion incorrecta");
                    return;
                }
                
                switch (opcion)
                {                  
                        
                    case 1:
                        IngresarStock();
                        break;
                    case 2:
                        MostrarStock();
                        break;
                    case 3:
                        MostrarLibroConMAyorStock();
                        break;
                    case 4:
                        TransferirDatos();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }

                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 0);
        }

        

        static void IngresarStock()
        {
            for (int i = 0; i < Libros.Length; i++)
            {
                for (int j = 0; j < Bibliotecas.Length; j++)
                {
                    Console.Write($"Ingrese el stock del libro: {Libros[i]}, en la Biblioteca: {Bibliotecas[j]}");
                    int cantidad;
                    while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 0)
                    {
                        Console.WriteLine("Stock invalido. Intente nuevamente.");
                    }

                    Stock[i, j] = cantidad;
                }
            }
                
        }

        static void MostrarStock()
        {
            Console.WriteLine("Stock de libros y bibliotecas: ");

            for (int i = 0;i < Libros.Length;i++)
            {
                Console.WriteLine($"Libro: {Libros[i]}");

                for(int j = 0;j < Bibliotecas.Length;j++)
                {
                    Console.WriteLine($"{Bibliotecas[j]}: {Stock[i, j]} ejemplares.");
                }

            }
        }

        static void MostrarLibroConMAyorStock()
        {
            int maxStock = 0;
            string libroMaxStock = "";

            for (int i = 0; i < Libros.Length; i++)
            {
                int total = 0;
                for (int j = 0; j < Bibliotecas.Length;j ++)
                {
                    total += Stock[i, j];
                }

                if (total > maxStock)
                {
                    maxStock = total;
                    libroMaxStock = Libros[i];
                }
            }

            Console.WriteLine($"El libro con mayor stock es: {libroMaxStock}, con {maxStock} ejemplares.");
        }

        static void TransferirDatos()
        {
            List<LibroConStock> lista = new List<LibroConStock>();

            for (int i = 0; i < Libros.Length; i++)
            {
                int total = 0;
                for (int j = 0; j < Bibliotecas.Length; j ++)
                {
                    total += Stock[i, j];
                }

                LibroConStock nuevo = new LibroConStock
                {
                    Nombre = Libros[i],
                    StockTotal = total
                };

                lista.Add( nuevo );
            }

            Console.WriteLine("Lista de libros con su stock total: ");
            foreach (var libro in lista)
            {
                Console.WriteLine($"Libro: {libro.Nombre}, Stock total: {libro.StockTotal}");
            }

        }

    }
}
