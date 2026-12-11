namespace OrganizadorDeTarefas
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Tarefa tarefa1 = new TarefaPessoal("Ir ao mercado", "Compras");
            Tarefa tarefa2 = new TarefaEscolar("Trabalho sobre herança", "Programação", new DateTime(2026, 12, 20));

            Console.WriteLine("=== ANTES DE CONCLUIR ===\n");
            tarefa1.ExibirDados();
            Console.WriteLine();
            tarefa2.ExibirDados();

            tarefa2.MarcarComoConcluida();

            Console.WriteLine("\n=== DEPOIS DE CONCLUIR A TAREFA ESCOLAR ===\n");
            tarefa1.ExibirDados();
            Console.WriteLine();
            tarefa2.ExibirDados();
        }
    }
}
