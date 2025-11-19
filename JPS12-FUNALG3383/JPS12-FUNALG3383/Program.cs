using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JPS12_FUNALG3383
{
    internal class Program
    {
        static string[] productos = { "inca cola 500ml", "oreo 120gr", "inca chips 320gr" };
        static int[]numeros = { 5   ,   10   ,  3 };
        static void Main(string[] args)
        {
            //insertar();
            Console.WriteLine("desordenados");
            mostrar();
            Console.WriteLine("ordenados");
            ordenamientoproductos();
            buscarproductos();
        }

        static void insertar() 
        {
        }
        static void mostrar()
        {
            for (int i = 0; i < productos.Length; i++)
            {
                Console.WriteLine(productos[i]+" S/. "+ numeros[i]);
            }
        }
        static void ordenamientoproductos()
        {
            for (int i = 0; i < productos.Length; i++) //ejecutar segun la longitud
            {
                for (int j = 0; j < productos.Length-1; j++)
                {
                    string p1 = productos[j];
                    string p2 = productos[j+1];
                    if (p1[0] > p2[0])
                    {
                      string silla =productos[j];
                        productos[j]= productos[j+1];
                        productos[j+1]=silla;
                    }               
                }
            }
            mostrar();

        }
        static void buscarproductos()
        {
            Console.WriteLine("ingrese el producto a buscar: ");
            string buscando=Console.ReadLine();
            Console.WriteLine("╔═════════════════╗");
            Console.WriteLine("║");
            for(int i = 0;i < productos.Length;i++)
            {
                if(productos[i].Contains(buscando))
                {
                    Console.WriteLine("Productos encontrados");
                    Console.WriteLine();
                    Console.WriteLine("{0} , S/.{1}", productos[i], numeros[i]);
                }

            }

        }
        static void ordenamientoBurbuja()
        {
            for (int i = 0; i < numeros.Length; i++) //ejecutar segun la longitud
            {
                for (int j = 0; j < numeros.Length - 1; j++) //para realizar la comparacion de cada par de N°              
                {         // 5 - 20 -1 - 30 - 50 - 7
                          //indice  0    1   2   3    4    5
                          //j=1[20]             j=2[1]
                    if (numeros[j] > numeros[j + 1])// (20>1) = true
                    {
                        int silla = numeros[j];//silla=20
                        numeros[j] = numeros[j + 1];
                        numeros[j + 1] = silla;
                    }
                }
            }
            mostrar();

        }
    }
}
