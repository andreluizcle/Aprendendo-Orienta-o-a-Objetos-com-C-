namespace ScreenSound.Modelos;
internal class Podcast
{
    private List<Episodios> ListaDeEpisodios = new List<Episodios>();

    public Podcast(string host, string nome)
    {
        Host = host;
        Nome = nome;
    }

    public string Host { get; }
    public string Nome { get; }
    public int TotalEpisodios => ListaDeEpisodios.Count;
    

    public void AdicionarEpisodios(Episodios ep)
    {
        ListaDeEpisodios.Add(ep);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"\nHost: {Host} - Podcast: {Nome} \n");
        Console.WriteLine("\n Episodios");
        foreach (Episodios episodios  in ListaDeEpisodios.OrderBy(ep => ep.Ordem))
        {
            Console.WriteLine($"\n {episodios.Resumo}");
        }
        Console.WriteLine($"\nTotal de Episodios: {TotalEpisodios}");
    }
}