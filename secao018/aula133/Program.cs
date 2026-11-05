using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace aula133
{
    internal class Program
    {
        private static int contarAte = 10;

        static void Main(string[] args)
        {

            Thread t = new Thread(Contar);

            Console.WriteLine("Task Principal contará até: " + contarAte);
            Console.WriteLine("Task Secundária contará até: " + contarAte);
            Console.WriteLine();

            t.Start();

            for (sbyte i = 1; i <= contarAte;  i++)
            {

                Console.WriteLine("Task principal: " + i);

            }

            Console.ReadKey();

        }

        static void Contar()
        {

            for (sbyte i = 1; i <= contarAte; i++)
            {

                Console.WriteLine("Task secundária: " + i);
                Thread.Sleep(1000);

            }

        }
    }
}
