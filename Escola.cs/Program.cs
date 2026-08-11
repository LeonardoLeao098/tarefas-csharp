using System;

class Program
{
    static void Main(string[] args)
    {
        Aluno aluno1 = new()
        {
            Nome = "Zeca",
            Idade = 18
        };

        Aluno aluno2 = new()
        {
            Nome = "Leonardo",
            Idade = 21
        };

        Professor prof1 = new()
        {
            Nome = "Carlos"
        };

        Professor prof2 = new()
        {
            Nome = "Thamires"
        };

        Disciplina disc1 = new ()
        {
            Nome = "Cálculo Numérico Computacional"
        };

        Disciplina disc2 = new ()
        {
            Nome = "Arquitetura de Computadores Modernos"
        };

        Disciplina disc3 = new ()
        {
            Nome = "Sistemas Operacionais"
        };

        Disciplina disc4 = new ()
        {
            Nome = "Estrutura de Dados"
        };

        prof1.AddDisciplina(disc3, disc1);

        prof2.AddDisciplina(disc2, disc4);

       
    }
    
}
