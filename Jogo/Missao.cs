using rpgItem;
using rpgJogador;

namespace rpgMissao;

public enum IdMissao
{
    MissaoPolicial,
    MissaoEnfermeira,
    MissaoCientista,
    MissaoPadre,
    MissaoProfessora   
}
public class Missao
{
    public IdMissao Id;
    public string NomeDaMissao;
    public Item? ItemNecessario;
    public string Descricao;
    public Item? Recompensa;
    public bool Concluida = false;

    public Missao(IdMissao id, string nomedamissao, string descricao, Item? itemnecessario, Item? recompensa)
    {
        this.Id = id;
        this.NomeDaMissao = nomedamissao;
        this.Descricao = descricao;
        this.ItemNecessario = itemnecessario;
        this.Recompensa = recompensa;        
    }

    public static bool MissaoConcluida(Jogador jogador)
    {
        var missao = jogador.MissaoAtual;

        if (missao == null) return false;

        if (missao.Id == IdMissao.MissaoPadre && jogador.BillyEncontrado) return true;

        if (missao.Id == IdMissao.MissaoProfessora && jogador.MaryEncontrada) return true;

        if (missao.ItemNecessario == null) return false;
            
        return jogador.Inventario.ListarItens().Any(item => item.Nome == missao.ItemNecessario.Nome);
    }

    public static void MissaoAceita(Jogador jogador)
    {
        if(jogador.MissaoAtual != null)
        {
            CorConsole.EscreverLinha("\n\n- - - - - - - - - - - - - - - - - - - - - - - - - -  - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -\n", ConsoleColor.DarkGray);
            CorConsole.EscreverLinha("[ Você aceitou uma missão! ]\n", ConsoleColor.Cyan);
            CorConsole.EscreverLinha($"Missão: {jogador.MissaoAtual.NomeDaMissao}\n", ConsoleColor.Yellow);
            Console.WriteLine($"Objetivo: {jogador.MissaoAtual.Descricao}");
            CorConsole.EscreverLinha("- - - - - - - - - - - - - - - - - - - - - - - - - -  - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -\n", ConsoleColor.DarkGray);
        }
        
    }
}