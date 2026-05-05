using System;
using System.Collections.Generic;
using System.Text;

namespace trabalho6._2
{
    public abstract class Avaliacao : IAvaliavel
    {
        public double Nota { get; set; }
        public Avaliacao(double nota)
        {
            Nota = nota;
        }
        public abstract double CalcularNotaFinal();
    }
}
