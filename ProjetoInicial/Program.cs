using System.Globalization;

namespace ProjetoInicial
{
    internal class Program
    {
        internal class Program // Define a classe "Program", que será o ponto de entrada do programa
        {
            static void Main(string[] args) // Método principal do programa (executado primeiro quando roda o app)
            {
                Produto p = new Produto(); // Cria um novo objeto da classe Produto (instancia um produto vazio)

                Console.WriteLine("Envie o nome do produto:"); // Mostra uma mensagem pedindo dados ao usuário
                Console.Write("Nome: "); // Escreve "Nome:" sem pular linha
                p.Nome = Console.ReadLine(); // Lê o texto digitado pelo usuário e armazena no campo Nome

                Console.Write("Preço: "); // Mostra "Preço:" sem pular linha
                p.Preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                // Lê o valor digitado, converte para double, 
                // usando CultureInfo.InvariantCulture para aceitar o ponto (.) como separador decimal

                Console.Write("Quantidade em estoque: "); // Mostra "Quantidade em estoque:" sem pular linha
                p.Quantidade = int.Parse(Console.ReadLine()); // Lê o valor digitado e converte para inteiro (int)

                Console.WriteLine("Dados do produto: " + p);
                // Mostra os dados do produto, chamando implicitamente o método ToString() da classe Produto
            }
        }
    }
}
