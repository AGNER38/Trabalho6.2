using System;
using System.Collections.Generic;
using System.Text;

namespace trabalho6._2
{
    public class Teste : Avaliacao
    {
        public Teste(double nota) : base(nota) { }
        public override double CalcularNotaFinal()
        {
            return Nota * 0.3;
        }
    }
    public class Projecto : Avaliacao
    {
        public Projecto(double nota) : base(nota) { }
        public override double CalcularNotaFinal()
        {
            return Nota * 0.3;
        }
    }
    public class ExameFinal : Avaliacao
    {
        public ExameFinal(double nota) : base(nota) { }
        public override double CalcularNotaFinal()
        {
            return Nota * 0.4;
        }
    }
}
