using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoInicial
{
    internal class Produto // Declara uma classe chamada "Produto", visível apenas dentro do assembly (internal)
    {
        public string? Nome; // Campo público que pode armazenar o nome do produto (pode ser nulo por causa do '?')
        public double Preco; // Campo público que armazena o preço do produto (número com casas decimais)
        public int Quantidade; // Campo público que armazena a quantidade disponível em estoque (número inteiro)

        public double ValorTotalEmEstoque() // Método público que calcula o valor total em estoque
        {
            return Preco * Quantidade; // Retorna o resultado do preço multiplicado pela quantidade
        }

        public override string ToString() // Sobrescreve o método ToString() da classe Object (para exibir como string)
        {
            return Nome + ", $" + Preco; // Retorna uma string com o nome do produto e o preço formatado
        }
    }
}
