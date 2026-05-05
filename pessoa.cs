using System;
using System.Collections.Generic;
using System.Text;

namespace trabalho6._2
{
    public abstract class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public Pessoa() { }
        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }
        public override string ToString()
        {
            return $"{Nome}({Idade} anos)";
        }
    }
}
