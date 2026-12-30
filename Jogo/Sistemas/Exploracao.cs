using rpgItem;
using rpgJogador;
using rpgNpc;
using rpgZombie;
using rpgMenuExploracao;
using rpgCombate;
using rpgMetodosDialogo;
using rpgNavegacao;
using rpgValidacaoInput;
using rpgTipoItem;
using rpgMapa;
using rpgTipoZombie;
using rpgConteudo;

namespace rpgExploracao;

public class Exploracao
{
    private readonly Jogador _jogador;
    private readonly MenuExploracao _menuExploracao = new MenuExploracao();
    private Navegacao navegacao = null!;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    private readonly Random _random;
    private readonly Mapa _mapa;

    public Exploracao(Jogador jogador, Random random, Mapa mapa)
    {
        this._jogador = jogador;
        this._random = random;
        this._mapa = mapa;
    }
    public void DefinirNavegacao(Navegacao navegacao)
    {
        this.navegacao = navegacao;
    }
    public bool Explorar()
    {
        while (true)
        {
            List<Item> itensLocal = _jogador.LocalAtual.Itens;
            List<Zombie> zombiesLocal = _jogador.LocalAtual.Zombies;
            List<Npc> npcsLocal = _jogador.LocalAtual.Npcs;
            
            if(_jogador.LocalAtual.Salas.Count != 0)
            {
                if(_jogador.SalaAtual == null)
                {
                    if (_jogador.MatouBoss) return true;
                    
                    navegacao.EscolherSala();

                    if (_jogador.SalaAtual == null) return true;
                }            

                if(_jogador.SalaAtual != null)
                {          
                    itensLocal = _jogador.SalaAtual.Itens;
                    zombiesLocal = _jogador.SalaAtual.Zombies;
                    npcsLocal = _jogador.SalaAtual.Npcs;
                }
            }    

            while (true)
            {           
                _menuExploracao.MostrarMenuExploracao();

                OpcoesExplorar escolha = _menuExploracao.ReceberOpcao();

                if(escolha == 0)
                {
                    if(_jogador.LocalAtual.Salas.Count > 0)
                    {
                        _jogador.SalaAtual = null;

                        break;
                    }

                    return true;
                }
                switch (escolha)
                {
                    case OpcoesExplorar.ProcurarItens:
                        ProcurarItens(itensLocal); 

                        break;
                    case OpcoesExplorar.ChecarArredores:
                        bool jogadorVivo = ExplorarArredores(zombiesLocal);

                        if(_jogador.MatouBoss) return true;

                        if(!jogadorVivo) return false;

                        break;
                    case OpcoesExplorar.ProcurarSobreviventes:
                        ProcurarSobreviventes(npcsLocal);
                        break;
                }                                      
            } 
        }
    }
    public void ProcurarItens(List<Item> itensLocal)
    {
        if(itensLocal.Count > 0)
        {
            Console.WriteLine("Explorando, você encontrou:\n");

            for(int i = 0; i < itensLocal.Count; i++)
            {
                Console.WriteLine($"— {i + 1} — {itensLocal[i].Nome}");
            }

            while(true)
            {
                Console.WriteLine("\nDigite o item que deseja coletar ou [0] para Voltar.");

                int escolhaItemColetar = _validacaoInput.OpcaoValidada(itensLocal.Count);

                if(escolhaItemColetar == 0)
                {
                    return;
                }

                Item item = itensLocal[escolhaItemColetar - 1];

                if(item.tipoItem == TipoItem.Mochila || item.tipoItem == TipoItem.Colete)
                {
                    _jogador.Inventario.EquiparItem(item, _jogador);

                    itensLocal.RemoveAt(escolhaItemColetar - 1);

                    return;
                }

                if(item.tipoItem == TipoItem.Mapa)
                {
                    _jogador.Inventario.EquiparItem(item, _jogador);

                    itensLocal.RemoveAt(escolhaItemColetar - 1);

                    return;
                }

                bool conseguiuGuardar = _jogador.Inventario.GuardarItem(item, _jogador);

                if(conseguiuGuardar)
                {
                    CorConsole.EscreverLinha($"Você coletou o item: {itensLocal[escolhaItemColetar - 1].Nome}\n", ConsoleColor.Green);

                    itensLocal.RemoveAt(escolhaItemColetar - 1);

                    return;
                }
                else
                {
                    return;
                }
            }    
        }
        else
        {
            Console.WriteLine("Você não encontrou nenhum item.\n");
        }
    }
    private bool HouveEmboscada(Zombie zombie)
    {
        if(zombie.ClasseZombie == TipoZombie.Final) return false;

        int diferencaAgilidade = zombie.Agilidade - _jogador.Agilidade;

        //minimo 10% de chance e no maximo 45%
        int chanceEmboscada = Math.Clamp(20 + diferencaAgilidade, 10, 45);

        return _random.Next(100) < chanceEmboscada;
    }
    public bool ExplorarArredores(List<Zombie> zombiesLocal)
    {
        while(zombiesLocal.Count > 0)
        {
            if(zombiesLocal.Count > 0)
            {
                var zombieNoLocal = zombiesLocal[0];
                bool ehChefe = zombieNoLocal.ClasseZombie == TipoZombie.Final;
                
                CorConsole.EscreverLinha(zombiesLocal.Count == 1 ? "Há 1 zombie aqui.\n" : $"Há {zombiesLocal.Count} zombies aqui.\n", ConsoleColor.Yellow);

                bool emboscada = HouveEmboscada(zombieNoLocal);

                if (!emboscada)
                {
                    Console.WriteLine(zombieNoLocal.DescricaoFisica);

                    Console.WriteLine("O que você quer fazer?\n");

                    Console.WriteLine("[1] Lutar");
                    Console.WriteLine("[0] Ignorar");

                    int escolhaCombate = _validacaoInput.OpcaoValidada(1);

                    if(escolhaCombate == 0)
                    {
                        Console.WriteLine(zombiesLocal.Count == 1 ? "Você ignorou o zombie.\n" : "Você ignorou os zombies.\n");

                        return true; 
                    }                    
                }
                else
                {
                    CorConsole.EscreverLinha("[ EMBOSCADA! ]\n", ConsoleColor.Red);
                    Console.WriteLine(zombieNoLocal.DescricaoFisica);
                }

                Combate combate = new Combate(_jogador, zombieNoLocal, _random, _mapa);
                bool jogadorVivo = combate.IniciarCombate(emboscada);

                if(_jogador.MatouBoss)
                {
                    return true;
                }

                if (!jogadorVivo)
                {
                    return false;
                }

                if(!zombieNoLocal.EstaVivo())
                {
                    zombiesLocal.RemoveAt(0);
                }         

                return true;
            }            
        }

        Console.WriteLine("Não há zombies aqui.\n");
        
        return true;
    }
    public void ProcurarSobreviventes(List<Npc> npcsLocal)
    {
        if(npcsLocal.Count == 0)
        {
            Console.WriteLine("Não há ninguém aqui.\n");
            return;
        }
        var npcNoLocal = npcsLocal[0];
        var metodosDialogo = new MetodosDialogo(_jogador, npcNoLocal, _mapa);

        bool ehCachorro = string.Equals(npcNoLocal.Nome, CatalogoNpcs.ObterDados("cachorro").Nome, StringComparison.OrdinalIgnoreCase);

        Console.WriteLine(npcNoLocal.DescricaoFisica);

        if (!ehCachorro)
        {
            Console.WriteLine("[1] Sim");
            Console.WriteLine("[0] Não");

            int escolhaConversa = _validacaoInput.OpcaoValidada(1);

            if(escolhaConversa == 0) return;
            
            metodosDialogo.DialogoComNpc();

            return;
        }   
        else
        {
            bool pegouCachorro = metodosDialogo.DialogoComCachorro();

            if (pegouCachorro)
            {
                npcsLocal.RemoveAt(0);
            }

            return;
        }
    }
}