using rpgJogador;
using rpgNpc;
using rpgMissao;
using rpgValidacaoInput;
using rpgGerenciadorMissoes;
using rpgMapa;
using rpgConteudo;

namespace rpgMetodosDialogo;

public class MetodosDialogo
{
    private readonly Jogador _jogador;
    private readonly Npc npc;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    private GerenciadorMissoes gerenciadorMissoes;
    private readonly Mapa _mapa;

    public MetodosDialogo(Jogador jogador, Npc npc, Mapa mapa)
    {
        this._jogador = jogador;
        this.npc = npc;
        this._mapa = mapa;

        gerenciadorMissoes = new GerenciadorMissoes(_jogador);
    }
    public bool DialogoComCachorro()
    {
        CorConsole.EscreverLinhaNpc("Cachorro:");
        Console.WriteLine("\n— Auau!!");

        Console.WriteLine("\n[1] Pegar Billy no colo");
        Console.WriteLine("[0] Voltar");

        int respostaPegarBilly = _validacaoInput.OpcaoValidada(1);

        if(respostaPegarBilly == 0) return false;

        Console.WriteLine("Billy fica feliz ao estar no seu colo. Você decide levá-lo de volta para o padre John.\n");

        _jogador.MarcarBillyEncontrado();

        return true;
    }
    public void DialogoComNpc()
    {
        if (npc.Dialogo is null) return;

        if (npc.MissaoJaFoiConcluida && npc.Dialogo.MissaoConcluida != null)
        {
            CorConsole.EscreverLinhaNpc($"{npc.Nome}: ");
            Console.WriteLine($"— {npc.Dialogo.MissaoConcluida}");

            Console.WriteLine("\n[0] Voltar");

            int escolhaMissaoConcluida = _validacaoInput.OpcaoValidada(0);

            return;
        }

        bool ehCrianca = string.Equals(npc.Nome, CatalogoNpcs.ObterDados("crianca").Nome, StringComparison.OrdinalIgnoreCase);

        CorConsole.EscreverLinhaNpc(npc.DisseQuemEra ? $"{npc.Nome}:" : "Pessoa desconhecida: ");
        Console.Write(npc.DisseQuemEra ? "— Ah, é você de novo!" : $"— {npc.Dialogo.Saudacao}");

        bool encerrarConversa = false;
        
        while (true)
        {
            Console.WriteLine("\n");

            List<Action> acoesDisponiveis = new List<Action>();
            int indice = 1;

            if (!npc.DisseQuemEra)
            {
                Console.WriteLine(ehCrianca ? $"[{indice}] Calma! Quem é você?" : $"[{indice}] Quem é você?");

                acoesDisponiveis.Add(() =>
                {
                    if (QuemEvoce(ehCrianca))
                    {
                        npc.MarcarDisseQuemEra();
                    }                   
                });

                indice++;
    
            }

            if (npc.DisseQuemEra && !npc.ContouOqAconteceu)
            {
                Console.WriteLine($"[{indice}] O que aconteceu?");

                acoesDisponiveis.Add(() =>
                {
                    OqueAconteceu(false); 

                    npc.MarcarContouOqAconteceu();
                }); 

                indice++;

            }
            else if (npc.ContouOqAconteceu)
            {
                Console.WriteLine($"[{indice}] Pode me lembrar o que aconteceu?");

                acoesDisponiveis.Add(() =>
                {
                    OqueAconteceu(true);
                });

                indice++;
            }

            if (npc.ContouOqAconteceu && !npc.OfereceuMissao)
            {
                Console.WriteLine($"[{indice}] Precisa de ajuda?");

                acoesDisponiveis.Add(() =>
                {
                    if(PrecisaDeAjuda(false, ehCrianca))
                    {
                        npc.MarcarOfereceuMissao();

                        encerrarConversa = true;
                    } 
                });

                indice++;
            }

            if (npc.OfereceuMissao && !npc.AceitouMissao)
            {
                Console.WriteLine($"[{indice}] Ainda precisa de ajuda?");

                acoesDisponiveis.Add(() =>
                {
                    if(PrecisaDeAjuda(true, ehCrianca)) encerrarConversa = true; 
                });

                indice++;
            }

            if (npc.AceitouMissao && !ehCrianca)
            {
                Console.WriteLine($"[{indice}] Estou trabalhando no que você pediu.");

                acoesDisponiveis.Add(() => 
                {
                    CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
                    Console.WriteLine("\n— Estou trabalhando no que você pediu.");
                    CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
                    Console.Write("\n— Ok, estou esperando...");
                });

                indice++;
            }

            if (npc.AceitouMissao && !ehCrianca)
            {
                Console.WriteLine($"[{indice}] Desculpe, não posso mais te ajudar.");

                acoesDisponiveis.Add(() => 
                {
                    CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
                    Console.WriteLine("\n— Desculpe, não posso mais te ajudar.");
                    CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
                    Console.Write("\n— Ah, certo...");                    

                    npc.CancelouMissao();

                    _jogador.MissaoAtual = null;
                });

                indice++;
            }

            if (npc.DisseQuemEra && npc.ContouOqAconteceu && npc.OfereceuMissao)
            {
                if (!_jogador.NpcsConhecidos.Contains(npc))
                {
                    _jogador.NpcsConhecidos.Add(npc);
                }
            }

            if (Missao.MissaoConcluida(_jogador) && !ehCrianca && _jogador.MissaoAtual == npc.Missao)
            {
                Console.WriteLine($"[{indice}] Conclui a missão.");

                acoesDisponiveis.Add(() =>
                {
                    CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
                    Console.WriteLine("\n— Conclui o que eu estava fazendo.");

                    bool ehPossivelAtualizarMissao = gerenciadorMissoes.AtualizarMissao();

                    if (ehPossivelAtualizarMissao)
                    {
                        if (npc.Dialogo.AgradecimentoMissao != null && ehPossivelAtualizarMissao)
                        {
                            CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
                            Console.WriteLine($"\n— {npc.Dialogo.AgradecimentoMissao.Replace("{nome}", _jogador.Nome)}");
                        }
                        if (npc.Missao?.Id == IdMissao.MissaoPolicial)
                        {
                            var salaArmas = _jogador.LocalAtual.Salas.FirstOrDefault(sala => sala.Nome.Equals("Sala de armas", StringComparison.OrdinalIgnoreCase));

                            if (salaArmas?.PortaTrancada != null)
                            {
                                salaArmas.PortaTrancada.MarcarPortaAberta();

                                CorConsole.EscreverLinha("\nA porta da Sala de armas agora está aberta!", ConsoleColor.Green);
                            }
                        }

                        if(_jogador.MissaoAtual != null)
                        {
                            gerenciadorMissoes.EntregarRecompensa(_jogador.MissaoAtual);

                            _jogador.MissaoAtual.Concluida = true;

                            _jogador.MissoesConcluidas.Add(_jogador.MissaoAtual);

                            if (gerenciadorMissoes.EhPossivelFazerAntidoto(_jogador.MissaoAtual))
                            {
                                Console.WriteLine("\nCom o diário aberto sobre a bancada, Freddie lê as anotações de Mark às pressas e aponta exatamente o que você precisa fazer.\n\nSeguindo as instruções passo a passo, você ajuda a separar os reagentes, controla o tempo de reação e ajusta as medidas exatas para evitar que a mistura se torne instável.\n\nA cada etapa concluída, o composto vai mudando de cor até finalmente se estabilizar dentro do frasco.\n\nO antídoto está pronto. Agora cabe a você decidir a hora certa de usá-lo e enfrentar o que resta lá dentro.\n");
                            }

                            _jogador.MissaoAtual = null;
                        }
                        
                        npc.MarcarMissaoJaFoiConcluida();
                    }
                });        
            }

            Console.WriteLine("[0] Sair da conversa");

            int escolhaDialogo = _validacaoInput.OpcaoValidada(acoesDisponiveis.Count);

            if(escolhaDialogo == 0) return;

            acoesDisponiveis[escolhaDialogo - 1].Invoke();

            if (npc.MissaoJaFoiConcluida || encerrarConversa) return;
        }
    }

    public bool QuemEvoce(bool ehCrianca)
    {
        if (npc.Dialogo is null) return false;

        CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
        Console.WriteLine(ehCrianca ? "— Calma! Quem é você?" : "— Quem é você?");

        CorConsole.EscreverLinhaNpc("\nPessoa desconhecida:");
        Console.WriteLine($"— {npc.Dialogo.Cumprimento}");

        Console.WriteLine("\n[1] Me chamo...");
        Console.WriteLine("[0] Voltar");

        int escolhaResponderNome = _validacaoInput.OpcaoValidada(1);

        if (escolhaResponderNome == 0)
        {
            return false;
        }
        
        CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
        Console.WriteLine($"— Me chamo {_jogador.Nome}.");

        if(npc.Dialogo.Introducao != null)
        {
            CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
            Console.Write("— " + npc.Dialogo.Introducao.Replace("{nome}", _jogador.Nome ));
        }

        return true;
    }
    public void OqueAconteceu(bool JaPerguntado)
    {
        if (npc.Dialogo is null) return;

        if(npc.Dialogo.Historia == null) return;

        CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
        Console.WriteLine(JaPerguntado ? "— Pode me lembrar o que aconteceu?" : "— O que aconteceu?");

        CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
        Console.Write("— " + npc.Dialogo.Historia);

        if(npc.Dialogo.HistoriaContinuacao != null)
        {
            Console.WriteLine("\n[1] Não sei se confio no que você diz.");
            Console.WriteLine("[0] Voltar");

            int escolhaResponderConfianca = _validacaoInput.OpcaoValidada(1);

            if(escolhaResponderConfianca == 0) return;

            CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
            Console.WriteLine("— Não sei se confio no que você diz.");

            CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
            Console.WriteLine("— " + npc.Dialogo.HistoriaContinuacao);         
        }
    }
      
    public bool PrecisaDeAjuda(bool JaPerguntado, bool ehCrianca)
    {
        if (npc.Dialogo is null) return false;

        if(npc.Dialogo.Missao == null) return false;

        CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
        Console.WriteLine(JaPerguntado ? "— Do que você precisa mesmo?" : "— Precisa de ajuda?");       

        CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
        Console.WriteLine("— " + npc.Dialogo.Missao);

        Console.WriteLine("\n[1] Certo, posso ajudar.");
        Console.WriteLine("[2] Desculpa, não posso ajudar.");
        Console.WriteLine("[0] Voltar");

        switch (_validacaoInput.OpcaoValidada(2))
        {
            case 1:
                if (AceitarMissao(ehCrianca)) return true;                
                else return false;
            case 2:
                return RecusarMissao();
            default:
                return false;
        }
    }

    public bool AceitarMissao(bool ehCrianca)
    {   
        if (npc.Dialogo is null) return false;

        if(!ehCrianca && npc.Missao == null) return false; 
                
        if(!ehCrianca && _jogador.MissaoAtual != null)
        {
            CorConsole.EscreverLinha("[ Você não pode aceitar outra missão enquanto a atual ainda não foi concluída ]\n", ConsoleColor.Red);

            CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
            Console.WriteLine("— No momento, estou cuidando de outra coisa, então não posso ajudar.");

            CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
            Console.WriteLine("— Ah, entendo...");

            return false;
        }

        CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
        Console.WriteLine("— Certo, posso ajudar.");

        if(npc.Dialogo.DespedidaMissaoAceitada != null)
        {
            CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
            Console.Write("— " + npc.Dialogo.DespedidaMissaoAceitada.Replace("{nome}", _jogador.Nome));
        }
        
        if(npc.Missao != null)
        {
            _jogador.MissaoAtual = npc.Missao;
            
            npc.MarcarAceitouMissao();

            Missao.MissaoAceita(_jogador);

            if (npc.Missao.Id == IdMissao.MissaoCientista)
            {
                _mapa.LiberarDiarioCientista();
            }  
        }

        if (ehCrianca)
        {
            _jogador.MarcarMaryEncontrada();
        }

        return true;
    }
    public bool RecusarMissao()
    {
        if (npc.Dialogo is null) return false;

        CorConsole.EscreverLinhaJogador($"{_jogador.Nome}:");
        Console.WriteLine("— Desculpa, não posso ajudar.");

        CorConsole.EscreverLinhaNpc($"\n{npc.Nome}:");
        Console.Write("— " + npc.Dialogo.DespedidaMissaoRecusada);  

        return true;
    }
}