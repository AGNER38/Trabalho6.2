using System;
using System.Collections.Generic;
using System.Text;

namespace trabalho6._2
{
    public class unidadeCurricular
    {
        public string Nome { get; set; }
   
        public List<Estudante> Estudantes { get; private set; } 
     
        public unidadeCurricular(string nome)
        {
            Nome = nome;
            Estudantes = new List<Estudante>();
        }
        public void InscreverEstudante(Estudante e)
        {
            Estudantes.Add(e);
        }
        public void EmitirPauta()
        {
            Console.WriteLine($"\n=== PAUTA: {Nome}===");

            var pauta = Estudantes
                .Select(e => new
            {
                Estudante = e,
                NotaFinal = e.CalcularNotaFinal()
            })
            .OrderByDescending(x => x.NotaFinal);
            foreach (var item in pauta)
            {
                Console.WriteLine(item.Estudante.Nome + " - " + item.NotaFinal);
            }
        }
    }
}
