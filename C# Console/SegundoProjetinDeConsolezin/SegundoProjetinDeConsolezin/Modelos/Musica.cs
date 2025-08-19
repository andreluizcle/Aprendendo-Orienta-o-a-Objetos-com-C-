namespace ScreenSound.Modelos;
internal class Musica //Classe
{
    public Musica(Banda artista, string nome, int duracao)
    {
        Artista = artista;
        Nome = nome;
        Duracao = duracao;
    }

    public string Nome { get; }
    public Banda Artista { get; }
    public int Duracao { get; }
    public bool Disponivel { get; set; } //Propriedade - Pascalcase Primeira letra Maiuscula
    public string DescricaoResumida => $"A Musica {Nome} pertence a banda {Artista}"; //Propriedade Somente Leitura



    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"\nNome da Musica: {Nome} \nArtista: {Artista.Nome} \nDuração: {Duracao} segundos");
        if (Disponivel)
        {
            Console.WriteLine("Disponível no Plano");
        }else 
        {
            Console.WriteLine("Não Disponível... Adquira o Premium");
        }
        
    }
}