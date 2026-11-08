using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula136
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Precisa de um valor alto para se notar que ambas as tarefas estão rodando simultaneamente.
            sbyte qtdMax = 20;

            Task.Run(() =>
            {

                for (sbyte j = 1; j < qtdMax; j++)
                {

                    Console.WriteLine("=> Segundário: " + j);

                }

            });

            // Thread principal
            for (sbyte i = 1; i <= qtdMax; i++)
            {

                Console.WriteLine("   Principal: " + i);

            }

        }
    }
}
