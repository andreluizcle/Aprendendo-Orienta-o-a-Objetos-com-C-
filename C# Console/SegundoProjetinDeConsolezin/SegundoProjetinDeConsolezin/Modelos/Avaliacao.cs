namespace ScreenSound.Modelos;
internal class Avaliacao
{
    public int Nota { get; }
    public static int QuantidadeDeObjetos = 0;

    public Avaliacao(int nota)
    {
        if (nota < 0) Nota = 0;
        if (nota > 10) Nota = 10;
        Nota = nota;
        QuantidadeDeObjetos++;
    }

    public static Avaliacao Parse (string txt)
    {
        int a = int.Parse(txt);
        return new Avaliacao(a);
    }
}