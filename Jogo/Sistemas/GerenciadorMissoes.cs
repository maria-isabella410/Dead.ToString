using rpgJogador;
using rpgMissao;
using rpgTipoItem;

namespace rpgGerenciadorMissoes;

public class GerenciadorMissoes
{
    private readonly Jogador _jogador;

    public GerenciadorMissoes(Jogador jogador)
    {
        this._jogador = jogador;
    }
    public bool AtualizarMissao()
    {
        if(_jogador.MissaoAtual == null) return false;

        if (!Missao.MissaoConcluida(_jogador)) return false;

        Missao missao = _jogador.MissaoAtual;

        bool missaoPossuiItemNecessario = missao.ItemNecessario != null;

        bool possuiItemNecessario = missaoPossuiItemNecessario && _jogador.Inventario.ListarItens().Any(item => item.Nome == missao.ItemNecessario!.Nome);

        if(missao.Recompensa != null)
        {
            bool inventarioCheio = _jogador.Inventario.EspacosOcupados >= _jogador.Inventario.Capacidade;

            if(inventarioCheio && !possuiItemNecessario)
            {
                CorConsole.EscreverLinha("\nSeu inventário está cheio! Libere espaço para receber sua recompensa.", ConsoleColor.Red);

                return false;
            }
        }

        if (possuiItemNecessario)
        {
            _jogador.Inventario.DescartarItemPorNome(missao.ItemNecessario!.Nome);
        }

        return true;
    }

    public void EntregarRecompensa(Missao missao)
    {
        if(missao.Recompensa != null)
        {
            _jogador.Inventario.GuardarItem(missao.Recompensa, _jogador);

            if(missao.Recompensa.tipoItem == TipoItem.ConsumivelAntidoto)
            {
                return;
            }
            else
            {
                CorConsole.EscreverLinha($"\nMissão concluída! O item de recompensa [{missao.Recompensa.Nome}] foi adicionado ao seu inventário.\n", ConsoleColor.Green);
            }
        }
        else if(missao.Recompensa == null && missao.Id == IdMissao.MissaoEnfermeira)
        {
            CorConsole.EscreverLinha("\nMissão concluída! A Enfermeira Grace irá tratar seus ferimentos.", ConsoleColor.Green);

            _jogador.MaximizarVida();

            CorConsole.EscreverLinha("\nApós uma sessão de cuidados, você se sente muito melhor.", ConsoleColor.Green);
            
            CorConsole.EscreverLinha($"\nHP: [{_jogador.Vida} / {_jogador.VidaMaxima}]", ConsoleColor.Green);
        }
    }
    public bool EhPossivelFazerAntidoto(Missao missao)
    {
        if (missao.Id != IdMissao.MissaoCientista) return false;

        if (!missao.Concluida) return false;

        return true;
    }
}