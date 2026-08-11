class Professor
{
    public string Nome { get; set; } = string.Empty;
    List<Disciplina> disciplinas = new List<Disciplina>();

    public void AddDisciplina(params Disciplina[] disciplina)
    {
        foreach(Disciplina disc in disciplina)
        {
            disciplinas.Add(disc); 
        }
    }

    public void ExibirFicha()
    {
        Console.WriteLine($"\n=== Professor(a) {Nome} ===");

        Console.WriteLine("\nDisciplinas lecionadas:\n");

        foreach(var disc in disciplinas)
        {
            Console.WriteLine($"{disc.Nome}");
        }
    }
}