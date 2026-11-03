using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula131
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] dirs;
            string dirsString = "";

            Console.WriteLine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));

            // Pasta onde está o .exe desse projeto.
            Console.WriteLine(Environment.CurrentDirectory);

            dirs = Environment.GetLogicalDrives();

            Console.WriteLine("\nUnidades detectadas: ");
            foreach (string d in dirs)
            {

                dirsString += d + Environment.NewLine;

            }

            Console.WriteLine(dirsString);

            Console.WriteLine("Variáveis do sistema (Path): ");
            Console.WriteLine(Environment.GetEnvironmentVariable("Path"));

            Console.WriteLine("\nNome do Usuário: " + Environment.UserName);
            Console.WriteLine("Nome do PC na rede: " + Environment.UserDomainName);
            Console.WriteLine("Qtd. de processadores: " + Environment.ProcessorCount);

            Console.ReadKey();
        }
    }
}
