using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula03
{
    public class Aluno // classe Aluno
    {
        public Aluno(int codigo, string nome)// metodo cosntrutor com parametros
        {
            this.codigo = codigo;
            this.nome = nome;
        }
        public int codigo { get; set; }// Atributos
        public string? nome { get; set; }
    }
}
