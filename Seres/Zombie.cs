using rpgAcaoZombie;
using rpgItem;
using rpgItensDoJogo;
using rpgSerVivo;
using rpgTipoZombie;

namespace rpgZombie;

public class Zombie : SerVivo
{
    public TipoZombie ClasseZombie {get; set;}
    public string Tipo {get; set;}
    List<string> DescricoesAtaque = new List<string>();

    public Zombie(int vidamaxima, int vida, int ataque, int defesa, int agilidade, string? descricaofisica, TipoZombie classezombie, string tipo, List<string> descricoesataque) : base(vidamaxima, vida, ataque, defesa, agilidade, descricaofisica)
    {
        this.ClasseZombie = classezombie;
        this.Tipo = tipo;
        this.DescricoesAtaque = descricoesataque;
    }

    public Item? GerarLoot(Random random)
    {
        int rolagem = random.Next(100);

        return ClasseZombie switch
        {
            TipoZombie.ComumFraco => rolagem < 30 ? ItensDoJogo.CriaAgua() : null,
            TipoZombie.ComumForte => rolagem < 45 ? ItensDoJogo.CriaBandagem() : null,
            TipoZombie.Jumper => rolagem < 50 ? ItensDoJogo.CriaMunicaoPistola() : null,
            TipoZombie.Tank => rolagem < 65 ? ItensDoJogo.CriaMunicaoShotgun() : null,
            _ => null
        };
    }

    public string ObterDescAtaque(Random random)
    {
        if (DescricoesAtaque.Count == 0) return "O zombie te ataca";
        return DescricoesAtaque[random.Next(DescricoesAtaque.Count)];
    }

    public AcaoZombie DecidirAcao(Random random, AcaoZombie acaoAnterior)
    {
        if(acaoAnterior == AcaoZombie.Carregar) return AcaoZombie.GolpePesado;

        int sorteio = random.Next(100);

        switch (ClasseZombie)
        {
            case TipoZombie.Tank:
                return sorteio < 30 ? AcaoZombie.Carregar : AcaoZombie.Atacar;
            case TipoZombie.Jumper:
                return sorteio < 20 ? AcaoZombie.GolpePesado : AcaoZombie.Atacar;
            default:
                return AcaoZombie.Atacar;
        }
    }
}