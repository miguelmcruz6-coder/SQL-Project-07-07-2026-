using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_07._07._2026.Services
{
    public class SQLservice
    {
        public void Menu()
        {
            Console.WriteLine("Digite o número ao lado da operação desejada:");
            Console.WriteLine("1 - Inserir nova pessoa");
            Console.WriteLine("2 - Editar pessoa");
            Console.WriteLine("3 - Remover pessoa");
            Console.WriteLine("4 - Procurar pessoa");
            Console.WriteLine("5 - Mostrar toda lista");
            Console.WriteLine("0 - Sair");
        }
        public void InserirPessoa()
        {
            Console.WriteLine("Digite");
        }
        public void EditarPessoa()
        {
            Console.WriteLine("Digite");
        }
        public void RemoverPessoa()
        {
            Console.WriteLine("Digite");
        }
        public string Procurar()
        {
            Console.Write("Digite o item que deseja procurar: ");
            string objeto = Console.ReadLine()!;
            bool continuar = true;
            while (continuar)
            {
                Console.WriteLine("Deseja adicionar mais algum item?(s/n)");
                if(Console.ReadLine()! == "n")
                {
                    Console.WriteLine("Estarei começando a pesquisa!");
                    continuar = false;
                }
                else
                {
                    Console.Write("Digite outro item para específicar: ");
                    objeto += $", {Console.ReadLine()!}";
                    Console.WriteLine("Adicionado com sucesso!");
                }
            }
            return objeto;
        }
    }
}