using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula138
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Task<int> tarefaRandom = Task.Factory.StartNew(() =>
            {
                return new Random().Next(100);
            });

            Task<int> tarefaDobrar = tarefaRandom.ContinueWith(num =>
            {
                return num.Result * 2;
            });

            Task<string> tarefaString = tarefaDobrar.ContinueWith(num =>
            {
                return "O valor final é: " + num.Result;
            });

            Console.WriteLine(tarefaString.Result);

            Console.ReadKey();

        }
    }
}
