using System;
using System.Collections.Generic;
using System.Text;

namespace trabalho6._2
{
    public abstract class Docente : Pessoa
    {
        public string Categoria { get; set; }
        public Docente(string nome, int idade, string categoria) : base(nome, idade)
            
        {
            Categoria = categoria;
        }
    }
    public class Titular : Docente
    {
        public Titular(string nome, int idade) : base(nome, idade, "Titular") { }
    }
    public class Assistente : Docente
    {
        public Assistente(string nome, int idade) : base(nome, idade, "Assistente") { }
    }
}
