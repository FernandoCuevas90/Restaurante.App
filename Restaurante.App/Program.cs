using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurante.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Floristeria floristeria = new Floristeria();
            FlorManager florManager = new FlorManager();    

            string opcion;

            do
            {
                Console.WriteLine("***** MENÚ DE OPCIONES *****");
                Console.WriteLine("1. Agregar flor");
                Console.WriteLine("2. Mostrar flores");
                Console.WriteLine("3. Flor más vendida");
                Console.WriteLine("4. Ingreso total del mes");
                Console.WriteLine("5. Total de flores vendidas");
                Console.WriteLine("6. Buscar flor por Id");
                Console.WriteLine("7. Eliminar flor por Id");
                Console.WriteLine("8. Salir");
                Console.WriteLine("Elige una opción: ");
                opcion = Console.ReadLine();

                switch(opcion)
                {
                    case "1":
                        //floristeria.agregarFlor();
                        florManager.AgregarFlorDesdeBD();
                        break;
                    case "2":
                        //floristeria.MostrarFlores();
                        florManager.MostrarFloresDesdeBD();
                        break;
                    case "3":
                        //floristeria.MostrarFlorMasVendida();
                        florManager.MostrarFlorMasVendidaDesdeBD();
                        break;
                    case "4":
                        //floristeria.IngresoTotalDeMes();
                        florManager.IngresoTotalDeMesDesdeBD();
                        break;
                    case "5":
                        //floristeria.MostrarTotalFloresVendidas();
                        florManager.MostrarTotalFloresVendidasDesdeBD();
                        break;
                    case "6":
                        florManager.BuscarFlorPorIDDesdeBD();
                        break;
                    case "7":
                        florManager.EliminarPorIdDesdeBD();
                        break;
                    case "8":
                        Console.WriteLine("¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente");
                        break;

                }


            } while (opcion != "8");



            /* int[] numMayor = new int[10];
             bool primerEsMayor = true;


             for (int i = 0; i < numMayor.Length; i++)
             {
                 Console.WriteLine("Ingresa un número: ");
                 int numero = int.Parse(Console.ReadLine());
                 numMayor[i] = numero;
             }

             int max = numMayor[0];
             int pos = 1;

             for (int i = 1; i < numMayor.Length; i++)
             {
                 if (numMayor[i] > max)
                 {
                     max = numMayor[i];
                     pos = i + 1;
                     primerEsMayor = false;
                 }
             }

             if(primerEsMayor)
             {
                 Console.WriteLine("El primer número es el más grande");

             }
             else
             {
                 Console.WriteLine("El número mayor es: " + max + " y su posición es la: " + pos + "°");
             }


             Console.WriteLine("Números ingresados: ");
                 foreach (int n in numMayor)
                 {
                     Console.WriteLine(+n);
                 }
            */
        }
    }
}