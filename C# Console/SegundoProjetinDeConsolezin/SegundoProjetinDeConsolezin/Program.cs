using ScreenSound.Modelos;
using Microsoft.Win32;
using System.Threading.Channels;

// Screen Sound 
//string a = "cu";
//Console.WriteLine($"Interpolção: {a}!");

//List <string> listaDasBandas = new List<string> { "cu" , "cu2" , "Orificio" };

internal class Program
{
    private static void Main(string[] args)
    {
        //ScreenSound.Modelos.Banda kkj = new ScreenSound.Modelos.Banda("kkj");
        Banda kkj = new Banda("kkj");
        kkj.AdicionarNota(new Avaliacao(10));
        kkj.AdicionarNota(new Avaliacao(8));
        kkj.AdicionarNota(new Avaliacao(6));
        Banda jkk = new Banda("jkk");

        Dictionary<string, Banda> dicionarioDasBandas = new();
        dicionarioDasBandas.Add(kkj.Nome, kkj);
        dicionarioDasBandas.Add(jkk.Nome, jkk);

        void ExibirLogo()
        {   //@ - Verbatim Literal - Mostrar String Extamente como ela é
            Console.WriteLine(@"
░█████╗░██╗░░██╗░█████╗░██╗░░░██╗  ██╗░░██╗░█████╗░██╗░░░░░██╗░░░░░░█████╗░
██╔══██╗██║░░██║██╔══██╗╚██╗░██╔╝  ██║░░██║██╔══██╗██║░░░░░██║░░░░░██╔══██╗
██║░░██║███████║██║░░██║░╚████╔╝░  ███████║███████║██║░░░░░██║░░░░░██║░░██║
██║░░██║██╔══██║██║░░██║░░╚██╔╝░░  ██╔══██║██╔══██║██║░░░░░██║░░░░░██║░░██║
╚█████╔╝██║░░██║╚█████╔╝░░░██║░░░  ██║░░██║██║░░██║███████╗███████╗╚█████╔╝
░╚════╝░╚═╝░░╚═╝░╚════╝░░░░╚═╝░░░  ╚═╝░░╚═╝╚═╝░░╚═╝╚══════╝╚══════╝░╚════╝░");
            Console.WriteLine("");
        }

        void ExibirTituloDaOpcao(string titulo)
        {
            int qtdLetras = titulo.Length;
            string asteriscos = string.Empty.PadLeft(qtdLetras, '*');
            Console.WriteLine(asteriscos + "\n" + titulo + "\n" + asteriscos + "\n");
        }

        void Joguinho()
        {
            Random random = new Random();
            int NumRandom = random.Next(1, 51);
            string NumDigitado = "";

            ExibirTituloDaOpcao("Descubra o numero q eu to pensando está entre 1 e 50");
            while (NumDigitado != NumRandom.ToString())
            {
                NumDigitado = Console.ReadLine()!;
            }
            Console.WriteLine("Boa Man");
            ExibirMenu();
        }

        void RegistrarBanda()
        {
            Console.Clear();
            ExibirTituloDaOpcao("Registrar Banda");
            Console.Write("Digite a banda que deseja registrar: ");
            string nomeDaBanda = Console.ReadLine()!;
            Banda banda = new Banda(nomeDaBanda);
            dicionarioDasBandas.Add(nomeDaBanda, banda);
            Console.WriteLine($"Banda {nomeDaBanda} Registrada com Sucesso...");
            Thread.Sleep(1500);
            Console.Clear();
            ExibirMenu();
        }

        void RegistrarAlbum()
        {
            Console.Clear();
            ExibirTituloDaOpcao("Registrar Album");
            Console.Write("Digite a banda que deseja registrar o Album: ");
            string nomeDaBanda = Console.ReadLine()!;
            Banda banda = new Banda(nomeDaBanda);

            if (dicionarioDasBandas.ContainsKey(nomeDaBanda))
            {
                Console.WriteLine("Digite o Titulo do Album: ");
                string titulo = Console.ReadLine()!;
                dicionarioDasBandas[nomeDaBanda].AdicionarAlbum(new Album(titulo));
                Console.WriteLine($"O Album {titulo} foi registrado para a Banda {nomeDaBanda} com Sucesso!");
            }
            else
            {
                Console.Write($"\nA banda {nomeDaBanda} não existe no sistema ainda...\n" + "Deseja Registrar? (S/N): ");
                if (Console.ReadKey().Key.ToString().ToUpper().Equals("S"))
                {
                    Console.ReadKey();
                    RegistrarBanda();
                }
                else
                {
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Thread.Sleep(1500);
            ExibirMenu();
        }

        void MostrarRegistroDasBandas()
        {
            Console.Clear();
            ExibirTituloDaOpcao("Bandas já Registradas");
            /*for(int i = 0; i<listaDasBandas.Count; i++)
            {
                Console.WriteLine(listaDasBandas[i]);
            }*/

            foreach (string banda in dicionarioDasBandas.Keys)
            {
                Console.WriteLine($"Banda: {banda}");
            }
            Console.WriteLine("\nDigite qualquer tecla para voltar");
            Console.ReadKey();
            Console.Clear();
            ExibirMenu();

        }

        void AvaliarBanda()
        {
            //Verificar se a Banda Existe
            //Atribuir nota
            Console.Clear();
            ExibirTituloDaOpcao("Avaliar Banda");

            Console.Write("Digite o Nome da Banda que deseja avaliar: ");
            string nomeBandaAvaliar = Console.ReadLine()!;

            if (dicionarioDasBandas.ContainsKey(nomeBandaAvaliar))
            {
                Banda banda = dicionarioDasBandas[nomeBandaAvaliar];
                Console.Write($"Digite uma nota para a banda {nomeBandaAvaliar}: ");
                Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                banda.AdicionarNota(nota);
                Console.WriteLine($"\nA Nota {nota.Nota} para a banda {nomeBandaAvaliar} foi Registrada com Sucesso!");
                Thread.Sleep(1500);
                Console.Clear();
                ExibirMenu();
            }
            else
            {
                Console.Write($"\nA banda {nomeBandaAvaliar} não existe no sistema ainda...\n" + "Deseja Registrar? (S/N): ");
                if (Console.ReadKey().Key.ToString().ToUpper().Equals("S"))
                {
                    Console.ReadKey();
                    RegistrarBanda();
                }
                else
                {
                    Console.ReadKey();
                    Console.Clear();
                    ExibirMenu();
                }
            }
        }

        void ExibirMediaBanda()
        {
            Console.Clear();
            ExibirTituloDaOpcao("Exibir Media da Banda");
            Console.Write("Digite a Banda que deseja ver a média: ");
            string nomeBandaMedia = Console.ReadLine()!;

            if (dicionarioDasBandas.ContainsKey(nomeBandaMedia))
            {
                //List<int> notasDaBanda = dicionarioDasBandas[nomeBandaMedia.ToUpper()];
                //Console.WriteLine(notasDaBanda.Average());
                double mediaDaBanda = dicionarioDasBandas[nomeBandaMedia].Media;
                Console.WriteLine($"Média da banda {nomeBandaMedia} é {mediaDaBanda}...");
                Console.WriteLine("Digite Qualquer tecla para Voltar...");
                Console.ReadKey();
                Console.Clear();
                ExibirMenu();
            }
            else
            {
                Console.Write($"\nA banda {nomeBandaMedia} não existe no sistema ainda...\n" + "Deseja Registrar? (S/N): ");
                if (Console.ReadKey().Key.ToString().ToUpper().Equals("S"))
                {
                    Console.ReadKey();
                    RegistrarBanda();
                }
                else
                {
                    Console.ReadKey();
                    Console.Clear();
                    ExibirMenu();
                }
            }
        }

        void ExibirMenu()
        {
            ExibirLogo();
            Console.WriteLine("Digite Respectivamente:");
            Console.WriteLine("1 - Registrar uma Banda");
            Console.WriteLine("2 - Exibir todas as bandas");
            Console.WriteLine("3 - Avaliar uma banda");
            Console.WriteLine("4 - Exibir a Média de uma Banda");
            Console.WriteLine("-1 - Para Sair");
            Console.WriteLine("10 - Joguininho");

            Console.Write("\n Digite sua opção: ");
            string opcaoEscolhida = Console.ReadLine()!;//! - para não retornar valor nulo
            int opcaoEscolhidaNum = int.Parse(opcaoEscolhida);

            switch (opcaoEscolhidaNum)
            {
                case 1:
                    RegistrarBanda();
                    break;
                case 2:
                    MostrarRegistroDasBandas();
                    break;
                case 3:
                    AvaliarBanda();
                    break;
                case 4:
                    ExibirMediaBanda();
                    break;
                case -1:
                    Console.WriteLine("Vai sair poha nenhuma");
                    break;
                case 10:
                    Joguinho();
                    break;
                default:
                    Console.WriteLine("Nem pra escolher serve");
                    break;
            }
        }

        ExibirMenu();
    }
}