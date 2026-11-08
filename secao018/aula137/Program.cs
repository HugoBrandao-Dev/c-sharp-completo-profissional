using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula137
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Task[] tarefas =
            {
                Task.Factory.StartNew(() => { Console.WriteLine("1ª tarefa..."); }),
                Task.Factory.StartNew(() => { Console.WriteLine("2ª tarefa..."); }),
                Task.Factory.StartNew(() => { Console.WriteLine("3ª tarefa..."); })
            };

            // Tarefas são executadas antes de restante do código.
            Task.WaitAll(tarefas);

            Console.WriteLine("Principal!!");

            /*
             * Necessário para que as Threads e Tasks sejam executadas antes do
             * programa se encerrar.
             */
            Console.ReadKey();

        }
    }
}
