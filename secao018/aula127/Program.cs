using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula127
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TimeSpan horario1 = new TimeSpan(2, 30, 0);
            TimeSpan horario2 = new TimeSpan(4, 45, 0);
            TimeSpan somaComSinal = horario1 + horario2;
            TimeSpan subtracaoComSinal = horario2 - horario1;

            /*
             * .Add e .Subtract não mudam o valor original da variável. Por isso, 
             * é necessário fazer uma nova atribuição.
             */
            TimeSpan somaComMetodo = horario1.Add(horario2);
            TimeSpan subtracaoComMetodo = horario2.Subtract(horario1);

            short valor;

            Console.WriteLine("Valor a ser convetido: ");
            if (short.TryParse(Console.ReadLine(), out valor))
            {

                Console.WriteLine("Convertendo de HORAS: " + TimeSpan.FromHours(valor));
                Console.WriteLine("Convertendo de MINUTOS: " + TimeSpan.FromMinutes(valor));
                Console.WriteLine("Convertendo de SEGUNDOS: " + TimeSpan.FromSeconds(valor));
                Console.WriteLine("Convertendo de TICKS (nanosegundos): " + TimeSpan.FromTicks(valor));
                Console.WriteLine("Adição via sinal [04:45:00 + 02:30:00]: " + somaComSinal);
                Console.WriteLine("Subtração via sinal [04:45:00 - 02:30:00]: " + subtracaoComSinal);
                Console.WriteLine("Adição via método [04:45:00 + 02:30:00]: " + somaComMetodo);
                Console.WriteLine("Subtração via método [04:45:00 - 02:30:00]: " + subtracaoComMetodo);

            } else
            {
                Console.WriteLine("\n--- ERRO: Valor inválido.\n");
            }

            Console.ReadKey();
        }
    }
}
