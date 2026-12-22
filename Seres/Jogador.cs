using rpgArma;
using rpgInventario;
using rpgPessoa;
using rpgMissao;
using rpgLocal;
using rpgConsumivel;
using rpgSala;
using rpgNpc;

namespace rpgJogador;

public class Jogador : Pessoa
{
    public Inventario Inventario {get; private set;}
    public Arma? ArmaEquipada {get; private set;} = null;
    public bool MochilaEquipada {get; private set;} = false;
    public bool ColeteEquipado {get; private set;} = false;
    public bool ContemMapa {get; private set;} = false;
    public bool AceitouMissao {get; private set;} = false;    
    public bool BillyEncontrado {get; private set;} = false;
    public bool MaryEncontrada {get; private set;} = false;
    public bool TomouAntidoto {get; private set;} = false;
    public bool MatouBoss {get; private set;} = false;
    public bool EncerrouPeloMenu { get; private set; } = false;
    public Missao? MissaoAtual {get; set;}
    public Local LocalAtual {get; set;}
    public List<Npc> NpcsConhecidos = new List<Npc>();
    public Sala? SalaAtual {get; set;}
    public List<Missao> MissoesConcluidas = new List<Missao>();

    public Jogador(int vidamaxima, int vida, int ataque, int defesa, int agilidade, string? descricaofisica, string nome, Local localatual, Sala? salaatual) : base(vidamaxima, vida, ataque, defesa, agilidade, descricaofisica, nome)
    {
        this.Inventario = new Inventario(10);
        this.LocalAtual = localatual;
        this.SalaAtual = salaatual;
    }
    public void AumentarVidaMaxima(int valor)
    {
        this.VidaMaxima += valor;
    }
    public void MaximizarVida()
    {
        this.Vida = VidaMaxima;
    }
    public void EquiparArma(Arma arma)
    {
        this.ArmaEquipada = arma;
    }
    public void DesequiparArma()
    {
        if(ArmaEquipada != null)
        {
            this.ArmaEquipada = null;
        }
    }
    public void EquiparMochila()
    {
        this.MochilaEquipada = true;
    }
    public void EquiparColete()
    {
        this.ColeteEquipado = true;

        Defesa += 10;
    }
    public void GuardarMapa()
    {
        this.ContemMapa = true;
    }
    public void AceitarMissao()
    {
        this.AceitouMissao = true;
    }
    public void MarcarBillyEncontrado()
    {
        this.BillyEncontrado = true;
    }
    public void MarcarMaryEncontrada()
    {
        this.MaryEncontrada = true;
    }    
    public void MarcarBossDerrotado()
    {
        this.MatouBoss = true;
    }
    public void MarcarEncerrouPeloMenu()
    {
        this.EncerrouPeloMenu = true;
    }
    public void TomarAntidoto()
    {
        this.TomouAntidoto = true;
    }
    public int SeCurar(Consumivel consumivel)
    {
        int vidaAnterior = Vida;

        this.Vida = Math.Min(Vida + consumivel.QtdVidaRecuperada, VidaMaxima);

        return Vida - vidaAnterior;
    }
    public void ConheceNpc(Npc npc)
    {
        NpcsConhecidos.Add(npc);
    }
    public bool FinalizouJogo(bool matouBoss)
    {
        return matouBoss;
    }
}