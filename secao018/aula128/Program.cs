using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula128
{
    internal class Program
    {
        static void Main(string[] args)
        {

            short ano;
            byte mes;
            byte dia;

            Console.WriteLine("Now: " + DateTime.Now);
            Console.WriteLine("Now.Today: " + DateTime.Today);
            Console.WriteLine("Now.ToLongDateString: " + DateTime.Now.ToLongDateString());
            Console.WriteLine("Now.ToLongTimeString: " + DateTime.Now.ToLongTimeString());
            Console.WriteLine("Now.ToShortDateString: " + DateTime.Now.ToShortDateString());
            Console.WriteLine("Now.ToShortTimeString: " + DateTime.Now.ToShortTimeString());
            Console.WriteLine("Now.ToUniversalTime: " + DateTime.Now.ToUniversalTime());

            Console.WriteLine("\nPara alguns métodos é necessário passar argumentos.");
            Console.Write("Ano: ");
            if (short.TryParse(Console.ReadLine(), out ano))
            {

                Console.Write("Mês: ");
                if (byte.TryParse(Console.ReadLine(), out mes))
                {

                    Console.Write("Dia: ");
                    if (byte.TryParse(Console.ReadLine(), out dia))
                    {

                        Console.WriteLine("DaysInMonth: " + DateTime.DaysInMonth(ano, mes));
                        Console.WriteLine("isLeapYear (ano bissexto): " + DateTime.IsLeapYear(ano));
                        Console.WriteLine("Adicionando + 1 ano: " + (new DateTime(ano, mes, dia).AddYears(1)));
                        Console.WriteLine("Dia da semana: " + (new DateTime(ano, mes, dia).DayOfWeek));

                    }
                    else
                    {

                        Console.WriteLine("\n--- ERRO: Valor inválido.\n");

                    }

                }
                else
                {
                    Console.WriteLine("\n--- ERRO: Valor inválido.\n");
                }

            }
            else
            {
                Console.WriteLine("\n--- ERRO: Valor inválido.\n");
            }

            Console.ReadKey();

        }
    }
}
