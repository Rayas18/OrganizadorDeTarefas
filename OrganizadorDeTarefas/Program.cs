using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorDeTarefas
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Tarefa tarefa1 = new TarefaPessoal(
                "Organizar meu quarto",
                "Casa"
            );

          
            Tarefa tarefa2 = new TarefaEscolar(
                "Finalizar atividade de programação",
                "Programação",
                new DateTime(2026, 12, 15)
            );

          
            Console.WriteLine("===== MINHAS TAREFAS =====");

            tarefa1.ExibirDados();
            tarefa2.ExibirDados();

            tarefa1.MarcarComoConcluida();

            
            Console.WriteLine("\n===== APÓS CONCLUIR UMA TAREFA =====");

            tarefa1.ExibirDados();
            tarefa2.ExibirDados();

            Console.ReadLine();
        }
    }
}