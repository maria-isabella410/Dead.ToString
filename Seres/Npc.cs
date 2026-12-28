using rpgPessoa;
using rpgMissao;
using rpgDialogo;

namespace rpgNpc;

public class Npc : Pessoa
{
    public IdMissao? Missao {get; private set;}
    public Dialogo Dialogo {get; private set;}
    public bool ConversouTudo {get; private set;} = false;
    public bool DisseQuemEra {get; private set;} = false;
    public bool ContouOqAconteceu {get; private set;} = false;
    public bool OfereceuMissao {get; private set;} = false;
    public bool AceitouMissao {get; private set;} = false;
    public bool MissaoJaFoiConcluida {get; private set;} = false;

    public Npc(string nome, int vidamaxima, int vida, int ataque, int defesa, int agilidade, string? descricaofisica, IdMissao? missao, Dialogo dialogo) : base(vidamaxima, vida, ataque, defesa, agilidade, descricaofisica, nome)
    {
        this.Missao = missao;
        this.Dialogo = dialogo;
    }
    public void MarcarConversouTudo()
    {
        this.ConversouTudo = true;
    }
    public void MarcarDisseQuemEra()
    {
        this.DisseQuemEra = true;
    }
    public void MarcarContouOqAconteceu()
    {
        this.ContouOqAconteceu = true;
    }
    public void MarcarOfereceuMissao()
    {
        this.OfereceuMissao = true;
    }
    public void MarcarAceitouMissao()
    {
        this.AceitouMissao = true;
    }
    public void CancelouMissao()
    {
        this.AceitouMissao = false;
    }
    public void MarcarMissaoJaFoiConcluida()
    {
        this.MissaoJaFoiConcluida = true;
    }                    
}