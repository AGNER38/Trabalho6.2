using System;
using System.Collections.Generic;
using System.Text;

namespace trabalho6._2
{
    public class Estudante : Pessoa
    {
        public int Numero { get; set; }
        private List<Avaliacao> avaliacoes = new List<Avaliacao>();
        public Estudante(string nome, int idade, int numero) : base(nome, idade)
        {
            Numero = numero;
        }
        public void AdicionarAvaliacao(Avaliacao avaliacao)
        {
            avaliacoes.Add(avaliacao);
        }

        public double CalcularNotaFinal()
        {
            return avaliacoes.Sum(a => a.CalcularNotaFinal());
        }
        public override string ToString()
        {
            return $"{Numero}-{Nome}";
        }
    }
}
