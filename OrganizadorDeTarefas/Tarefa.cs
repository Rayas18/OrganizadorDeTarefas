using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorDeTarefas
{
    public abstract class Tarefa
    {
        public string Descricao { get; set; }
        public bool Concluida { get; private set; }

        public Tarefa(string descricao)
        {
            Descricao = descricao;
            Concluida = false;
        }

        public void MarcarComoConcluida()
        {
            Concluida = true;
        }

        public virtual void ExibirDados()
        {
            Console.WriteLine("Descrição: " + Descricao);
            Console.WriteLine("Concluída: " + (Concluida ? "Sim" : "Não"));
        }
    }
}