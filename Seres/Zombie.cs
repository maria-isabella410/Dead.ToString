using rpgAcaoZombie;
using rpgConteudo;
using rpgItem;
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
            TipoZombie.ComumFraco => rolagem < 30 ? CatalogoConsumiveis.Criar("agua") : null,
            TipoZombie.ComumForte => rolagem < 45 ? CatalogoConsumiveis.Criar("bandagem") : null,
            TipoZombie.Jumper => rolagem < 50 ? CatalogoMunicoes.Criar("municao_pistola") : null,
            TipoZombie.Tank => rolagem < 65 ? CatalogoMunicoes.Criar("municao_shotgun") : null,
            _ => null
        };
    }

    public string ObterDescAtaque(Random random)
    {
        if (DescricoesAtaque.Count == 0) return "O zombie te ataca";
        return DescricoesAtaque[random.Next(DescricoesAtaque.Count)];
    }

    private AcaoZombie DecidirAcaoDoChefe(int sorteio)
    {
        //a fase 2 so sera ativada quando a vida estiver abaixo de 50%
        bool fase2 = Vida <= VidaMaxima / 2;

        if(!fase2) return sorteio < 25 ? AcaoZombie.Carregar : AcaoZombie.Atacar;

        if(sorteio < 30) return AcaoZombie.Carregar;

        if(sorteio < 55) return AcaoZombie.AtaqueDuplo;

        return AcaoZombie.Atacar;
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
            case TipoZombie.Final:
                return DecidirAcaoDoChefe(sorteio);
            default:
                return AcaoZombie.Atacar;
        }
    }
}