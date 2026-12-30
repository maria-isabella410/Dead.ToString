using rpgLocal;
using rpgJogador;
using rpgItem;
using rpgSala;
using rpgConteudo;
using System.Runtime.CompilerServices;

namespace rpgMapa;

public class Mapa
{
    public List<Local> Locais {get; private set;}
    public Dictionary<string, Local> LocaisPorId {get; private set;} = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, Sala> SalasPorId {get; private set;} = new(StringComparer.OrdinalIgnoreCase);    
    public Local ruaPrincipal {get; private set;} = null!;
    public Local mercado {get; private set;} = null!;
    public Local igreja {get; private set;} = null!;
    public Local casaAbandonada {get; private set;} = null!;
    public Local hospital {get; private set;} = null!;
    public Local delegacia {get; private set;} = null!;
    public Local postoDeGasolina {get; private set;} = null!;
    public Local escola {get; private set;} = null!;
    public Local floresta {get; private set;} = null!;
    public Local biblioteca {get; private set;} = null!;
    public Local laboratorio {get; private set;} = null!;
    private readonly Random random;

    public Mapa(Random random)
    {
        this.random = random;

        var (locaisDict, salasDict) = CatalogoMapa.CarregarMapa(random);

        LocaisPorId = locaisDict;
        SalasPorId = salasDict;
        Locais = locaisDict.Values.ToList();

        ruaPrincipal = ObterLocalObrigatorio(locaisDict, "rua_principal");
        mercado = ObterLocalObrigatorio(locaisDict, "mercado");
        igreja = ObterLocalObrigatorio(locaisDict, "igreja");
        casaAbandonada = ObterLocalObrigatorio(locaisDict, "casa_abandonada");
        hospital = ObterLocalObrigatorio(locaisDict, "hospital");
        delegacia = ObterLocalObrigatorio(locaisDict, "delegacia");
        postoDeGasolina = ObterLocalObrigatorio(locaisDict, "posto_de_gasolina");
        escola = ObterLocalObrigatorio(locaisDict, "escola");
        floresta = ObterLocalObrigatorio(locaisDict, "floresta");
        biblioteca = ObterLocalObrigatorio(locaisDict, "biblioteca");
        laboratorio = ObterLocalObrigatorio(locaisDict, "laboratorio");            
    }

    private static Local ObterLocalObrigatorio(Dictionary<string, Local> locais, string id)
    {
        if(!locais.TryGetValue(id, out var local)) throw new InvalidOperationException($"Local obrigatório '{id}' não encontrado em mapa.json.");

        return local;
    }

    // como o mapa deve ficar:
    //
    //                        Floresta
    //                           │
    //                           │
    //                        Igreja
    //                           │
    //                           │
    //                 Rua Principal
    //                 /     │      \
    //                /      │       \
    //         Mercado   Delegacia   Escola
    //            │          │          │
    //            │      Posto de       │
    //            │      Gasolina       │
    //            │          │          │
    //     Casa Abandonada   │     Biblioteca
    //            │          │          │
    //            └────── Hospital ─────┘
    //                       │
    //                       │
    //                  Laboratório
    public void MostrarMapa(Jogador jogador)
    {
        void EscreverLocal(Local local, string texto)
        {
            if (jogador.LocalAtual == local)
            {
                CorConsole.Escrever(texto, ConsoleColor.Cyan);
            }
            else
            {
                Console.Write(texto);
            }
        }

        Console.WriteLine();
        Console.Write("                           "); EscreverLocal(floresta, "Floresta"); Console.WriteLine();
        Console.WriteLine("                              │");
        Console.WriteLine("                              │");
        Console.Write("                           "); EscreverLocal(igreja, "Igreja"); Console.WriteLine();
        Console.WriteLine("                              │");
        Console.WriteLine("                              │");
        Console.Write("                    "); EscreverLocal(ruaPrincipal, "Rua Principal"); Console.WriteLine();
        Console.WriteLine("                    /     │      \\");
        Console.WriteLine("                   /      │       \\");
        Console.Write("            "); EscreverLocal(mercado, "Mercado");
        Console.Write("   "); EscreverLocal(delegacia, "Delegacia");
        Console.Write("   "); EscreverLocal(escola, "Escola"); Console.WriteLine();
        Console.WriteLine("               │          │          │");
        Console.Write("               │      "); EscreverLocal(postoDeGasolina, "Posto de"); Console.WriteLine("       │");
        Console.Write("               │      "); EscreverLocal(postoDeGasolina, "Gasolina"); Console.WriteLine("       │");
        Console.WriteLine("               │          │          │");
        Console.Write("        "); EscreverLocal(casaAbandonada, "Casa Abandonada");
        Console.Write("   │     "); EscreverLocal(biblioteca, "Biblioteca"); Console.WriteLine();
        Console.WriteLine("               │          │          │");
        Console.Write("               └────── "); EscreverLocal(hospital, "Hospital"); Console.WriteLine(" ─────┘");
        Console.WriteLine("                          │");
        Console.WriteLine("                          │");
        Console.Write("                     "); EscreverLocal(laboratorio, "Laboratório"); Console.WriteLine();
        Console.WriteLine();

        if (jogador.LocalAtual != null)
        {
            CorConsole.Escrever("● Local atual: ", ConsoleColor.Cyan);
            Console.WriteLine(jogador.LocalAtual.Nome);
            Console.WriteLine();
        }
    }  
    public void MostrarLocalAtual(Jogador jogador)
    {
        if (jogador.LocalAtual == null) return;

        Console.WriteLine("\nAtualmente, você está em:\n");
        CorConsole.EscreverLinha($"[ {jogador.LocalAtual.Nome} ]\n", ConsoleColor.Cyan);
        Console.WriteLine($"— {jogador.LocalAtual.Descricao} —\n");
    }
    public void AdicionarLootNoLocal(Item item, Local local)
    {
        local.AdicionarItem(item);
    }
    public void AdicionarLootNaSala(Item item, Sala sala)
    {
        sala.AdicionarItem(item);
    }
    private bool diarioCientistaLiberado = false;

    public void LiberarDiarioCientista()
    {
        if (diarioCientistaLiberado) return;

        Sala? salaArquivos = null;

        SalasPorId.TryGetValue("sala_de_arquivos", out salaArquivos);

        //fallback
        salaArquivos ??= biblioteca.Salas.FirstOrDefault(sala => sala.Nome.Equals("Sala de Arquivos", StringComparison.OrdinalIgnoreCase));

        if (salaArquivos == null) return;

        Item diario = CatalogoItensEspeciais.Criar("diario");

        salaArquivos.AdicionarItem(diario);

        diarioCientistaLiberado = true;
    }
}