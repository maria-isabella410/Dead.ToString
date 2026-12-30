using rpgItem;
using rpgTipoArma;
using rpgTipoMunicao;
using rpgTipoItem;
using rpgInventario;

namespace rpgArma;

public class Arma : Item
{
    public int Dano {get; private set;}
    public TipoArma Tipo {get; private set;}
    public TipoMunicao? TipoMunicao {get; private set;}
    public int? CapacidadeMunicao {get; private set;} = null;
    public int? Municao {get; private set;} = null;
    private readonly List<string> DescricoesAtaque = new List<string>();

    public Arma(string nome, string descricao, int dano, TipoArma tipo, TipoMunicao? tipomunicao, int? capacidademunicao, int? municao, List<string> descricoesataque, string? textodiario) : base(nome, descricao, TipoItem.Arma, textodiario)
    {
        this.Dano = dano;
        this.Tipo = tipo;
        this.TipoMunicao = tipomunicao;
        this.CapacidadeMunicao = capacidademunicao;
        this.Municao = municao;
        this.DescricoesAtaque = descricoesataque;
    }
    public string ObterDescAtaque(Random random)
    {
        if (DescricoesAtaque.Count == 0) return $"Você ataca com a {Nome}";
        
        return DescricoesAtaque[random.Next(DescricoesAtaque.Count)];
    }
    public bool TemMunicao()
    {
        if(Municao == 0) return false;
        else return true;
    }
    public void GastarMunicao()
    {
        Municao--;

        if(Municao < 0) Municao = 0;
    }
    public bool Recarregar(Inventario inventario)
    {
        if(CapacidadeMunicao != null && Municao != null && TipoMunicao != null)
        {
            if (!PodeRecarregar())
            {
                return false;
            }

            if (Municao == CapacidadeMunicao)
            {
                Console.WriteLine("\nSua arma já está carregada!\n");
                
                return false;
            }

            int quantidadeNecessaria = CapacidadeMunicao.Value - Municao.Value;       

            int quantidadeObtida = inventario.RetirarMunicao(TipoMunicao.Value, quantidadeNecessaria);

            if (quantidadeObtida == 0)
            {
                CorConsole.EscreverLinha("\nVocê não possui munição compatível!\n", ConsoleColor.Red);
                return false;
            }
            
            Municao += quantidadeObtida;

            CorConsole.EscreverLinha($"\nVocê recarregou sua arma! (+{quantidadeObtida} balas)\n", ConsoleColor.Cyan);

            return true;            
        }
        return false;
    }
    public bool PodeRecarregar()
    {
        return Tipo != TipoArma.Faca;
    }
}