using System;

namespace trabalho6._2
{
    class Program
    {
        static void Main(string[] args)
        {
            unidadeCurricular uc = new unidadeCurricular("Algoritmo");
            Estudante e1 = new Estudante("Ana", 20, 1);
            Estudante e2 = new Estudante("Bruno", 22, 2);
            e1.AdicionarAvaliacao(new Teste(14));
            e1.AdicionarAvaliacao(new Projecto(15));
            e1.AdicionarAvaliacao(new ExameFinal(16));

            e2.AdicionarAvaliacao(new Teste(14));
            e2.AdicionarAvaliacao(new Projecto(15));
            e2.AdicionarAvaliacao(new ExameFinal(11));
            uc.Estudantes.Add(e1);
            uc.Estudantes.Add(e2);
            uc.EmitirPauta();
        }
    }
}
