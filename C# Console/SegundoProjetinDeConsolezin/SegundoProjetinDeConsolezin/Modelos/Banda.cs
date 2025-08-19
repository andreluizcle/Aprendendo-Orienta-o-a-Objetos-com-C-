namespace ScreenSound.Modelos;
internal class Banda
{   private List<Avaliacao> notas = new List<Avaliacao>();
    private List<Album> ListaAlbum = new List<Album>();

    public Banda(string nome)
    {
        Nome = nome;
    }

    public string Nome { get; }
    public double Media
    {
        get 
        { 
            if(notas.Count == 0) return 0;
            else return notas.Average(a => a.Nota);
        }
    }

    public void AdicionarNota(Avaliacao nota)
    {
        notas.Add(nota);
    }

    public void AdicionarAlbum(Album album)
    {
        ListaAlbum.Add(album);
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"\nDiscografia da Banda {Nome}");
        foreach (Album album in ListaAlbum) 
        {
            Console.WriteLine($"Album: {album.Nome} ({album.DuracaoTotal})");
        }
    }
}