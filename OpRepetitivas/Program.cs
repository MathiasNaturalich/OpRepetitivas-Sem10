using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace OpRepetitivas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Serie Fibonacci");
            seriefibonacci();
            nparesentrelimites();
        }
        static void seriefibonacci() {
            Console.WriteLine("Ingrese la cantidad de numeros para serie: ");
            var n = int.Parse(Console.ReadLine());
            int t1 = 0, t2 = 1;
            Console.Write($"{t1},{t2},");
            for (int i = 0; i < n; i++) {
                int temp = t1;
                t1 = t2;
                t2 = temp + t1;
                Console.Write($"{t2},");
            }
        }
        static void nparesentrelimites() {
            int a, b, contador = 0;
            Console.WriteLine("Ingrese Limite Inferior: ");
            a= int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese Limite Superior: ");
            b = int.Parse(Console.ReadLine());

            if (a > b) {
                int tmp = a;
                a = b;
                b = tmp;
            }
            int num = a;
            while (num <= b)
            {
                if (num % 2 == 0) {
                    Console.Write($"{num}, ");
                    contador++;
                }
                num++;
            }
            Console.WriteLine();
            Console.WriteLine($"Total numeros pares: {contador}");
        }
    }
}
