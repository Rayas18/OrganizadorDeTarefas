using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorDeTarefas
{
    internal class TarefaPessoal : Tarefa
    {
        public string Categoria { get; set; }

        public TarefaPessoal(string descricao, string categoria)
            : base(descricao)
        {
            Categoria = categoria;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("\n--- TAREFA PESSOAL ---");
            base.ExibirDados();
            Console.WriteLine("Categoria: " + Categoria);
        }
    }
}