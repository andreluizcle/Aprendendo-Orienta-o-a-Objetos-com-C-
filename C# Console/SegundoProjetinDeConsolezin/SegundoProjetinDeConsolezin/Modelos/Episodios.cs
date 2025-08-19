namespace ScreenSound.Modelos;
internal class Episodios
{
    private List<string> convidados = new List<string>();

    public Episodios(string titulo, int duracao, int ordem)
    {
        Titulo = titulo;
        Duracao = duracao;
        Ordem = ordem;
    }

    public string Titulo { get; }
    public int Duracao { get; }
    public int Ordem { get; }
    public string Resumo => $"Titulo: {Titulo} \nOrdem: {Ordem} \nDuração: {Duracao} Minutos \nConvidados - {string.Join(", ", convidados)}";


    public void AdicionarConvidados(string nome)
    {
        convidados.Add(nome);
    }
}