using rpgArma;
using rpgConsumivel;
using rpgItem;
using rpgChave;
using rpgJogador;
using rpgMunicao;
using rpgTipoMunicao;

namespace rpgInventario;

public class Inventario
{
    private List<Item> Itens {get; set;}
    public int Capacidade {get; private set;} = 10;
    public int EspacosOcupados {get {return Itens.Count;}}

    public Inventario(int capacidade)
    {
        Itens = new List<Item>();
        this.Capacidade = capacidade;
    }
    public IReadOnlyList<Item> ListarItens()
    {        
        return Itens.AsReadOnly();
    }
    public bool InspecionarItem(Item item)
    {
        if(item.tipoItem == rpgTipoItem.TipoItem.Diario)
        {
            return true;
        } 
        else
        {
            Console.WriteLine($"\n[{item.Nome}] — {item.Descricao}\n");
            
            return false;
        }
    }
    public List<Arma> ListarArmas()
    {
        return Itens.OfType<Arma>().ToList();
    }
    public List<Consumivel> ListarConsumiveis()
    {
        return Itens.OfType<Consumivel>().ToList();
    }
    public List<Chave> ListarChaves()
    {
        return Itens.OfType<Chave>().ToList();;
    }
    public bool GuardarItem(Item item, Jogador _jogador)
    {
        if(Itens.Count >= Capacidade)
        {
            CorConsole.EscreverLinha($"Seu inventário está cheio. Descarte um item para coletar o outro. [{_jogador.Inventario.EspacosOcupados} / {_jogador.Inventario.Capacidade}]\n", ConsoleColor.Red);

            return false;
        }

        Itens.Add(item);

        return true;
    }
    public void EquiparItem(Item item, Jogador _jogador)
    {
        if(item.tipoItem == rpgTipoItem.TipoItem.Mapa)
        {
            _jogador.GuardarMapa();

            CorConsole.EscreverLinha("Agora, você possui o mapa da cidade.\n", ConsoleColor.Cyan);
        }

        if(item.tipoItem == rpgTipoItem.TipoItem.Mochila)
        {
            _jogador.EquiparMochila();

            this.Capacidade = 15;

            CorConsole.EscreverLinha("Agora, você possui uma mochila. (Inventário capacidade: [10] -> [15])\n", ConsoleColor.Cyan);
        }

        if(item.tipoItem == rpgTipoItem.TipoItem.Colete)
        {
            int defesaAnterior = _jogador.Defesa;

            _jogador.EquiparColete();

            CorConsole.EscreverLinha($"Agora, você possui um colete. (Defesa: [{defesaAnterior}] -> [{_jogador.Defesa}])\n", ConsoleColor.Cyan);
        }
    }
    public void EquiparArma(Arma arma, Jogador _jogador)
    {
        _jogador.EquiparArma(arma);

        CorConsole.EscreverLinha($"Você equipou: {arma.Nome}\n", ConsoleColor.Cyan);
    }
    public void DescartarItem(Item item)
    {
        Itens.Remove(item);
    }
    public bool DescartarItemPorNome(string nome)
    {
        Item? item = Itens.FirstOrDefault(i => i.Nome == nome);

        if (item == null)
        {
            return false;
        }

        Itens.Remove(item);

        return true;
    }
    public int RetirarMunicao(TipoMunicao tipo, int quantidadeNecessaria)
    {
        int quantidadeRestante = quantidadeNecessaria;

        for (int i = Itens.Count - 1; i >= 0; i--)
        {
            if (Itens[i] is Municao municao && municao.TipoMunicao == tipo)
            {
                int quantidadeRetirada = municao.Consumir(quantidadeRestante);

                quantidadeRestante -= quantidadeRetirada;

                if (municao.Quantidade == 0)
                {
                    Itens.RemoveAt(i);
                }

                if (quantidadeRestante == 0)
                {
                    break;
                }
            }
        }

        return quantidadeNecessaria - quantidadeRestante;
    }
}