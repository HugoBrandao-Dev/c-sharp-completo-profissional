using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula126
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Random rd = new Random();
            Random rdComSeed = new Random(100);

            byte min;
            byte max;

            Console.WriteLine("=> GERADOR DE VALORES <=\n");

            Console.Write("Digite o menor valor [0 a 100]: ");
            if (byte.TryParse(Console.ReadLine(), out min))
            {

                Console.Write("Digite o maior valor [0 a 100]: ");
                if (byte.TryParse(Console.ReadLine(), out max))
                {

                    if (min < max)
                    {

                        // Nunca vai até o max, por isso é necessário somar 1.
                        Console.WriteLine(rd.Next(min, max + 1));

                    } else
                    {

                        Console.WriteLine("Erro: min > max");

                    }

                } else
                {

                    Console.WriteLine("\n--- ERRO: Valor inválido.\n");

                }

            } else
            {

                Console.WriteLine("\n--- ERRO: Valor inválido.\n");

            }

            Console.WriteLine("Um valor aleatório INTEIRO: " + rd.Next());
            Console.WriteLine("Um valor aleatório DECIMAL: " + rd.NextDouble());
            Console.WriteLine("Um valor aleatório com SEED 100 no .Next: " + rd.Next(100));
            Console.WriteLine("Um valor aleatório com SEED DE MILISEGUNDOS: " + rd.Next(DateTime.Now.Millisecond));
            Console.WriteLine("Um valor fixo na SEED do Random: " + rdComSeed.Next());

            Console.ReadKey();
        }
    }
}
