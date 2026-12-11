namespace OrganizadorDeTarefas
{
    public abstract class Tarefa
    {
        private string _descricao;
        private bool _concluida;

        public string Descricao
        {
            get { return _descricao; }
            private set { _descricao = value; }
        }

        public bool Concluida
        {
            get { return _concluida; }
            private set { _concluida = value; }
        }

        protected Tarefa(string descricao)
        {
            _descricao = descricao;
            _concluida = false;
        }

        public void MarcarComoConcluida()
        {
            Concluida = true;
        }

        public virtual void ExibirDados()
        {
            Console.WriteLine($"Descrição: {Descricao}");
            Console.WriteLine($"Status: {(Concluida ? "Concluída" : "Pendente")}");
        }
    }
}
