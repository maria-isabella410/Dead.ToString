using rpgJogador;
using rpgLocal;
using rpgSala;
using rpgChave;
using rpgValidacaoInput;
using rpgPorta;
using rpgItem;
using rpgExploracao;
using rpgTipoZombie;

namespace rpgNavegacao;

public class Navegacao
{
    private readonly Jogador _jogador;
    private readonly Random _random;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    private Exploracao exploracao = null!;
    
    public Navegacao(Jogador jogador, Random random)
    {
        this._jogador = jogador;
        this._random = random;
    }
    public void DefinirExploracao(Exploracao exploracao)
    {
        this.exploracao = exploracao;
    }
    private enum OpcoesDirecao
    {
        Norte = 'N',
        Leste = 'L',
        Oeste = 'O',
        Sul = 'S',
        Voltar = 'V'
    }
    public void MostrarDirecoes(Local local)
    {
        Console.WriteLine($"Para onde deseja ir? (Local atual: {_jogador.LocalAtual.Nome})\n");

        bool temMapa = _jogador.ContemMapa;

        if(local.Norte != null)
        {
            string nomeNorte = (temMapa || local.Norte.FoiVisitado) ? local.Norte.Nome : "??? (Desconhecido)";
            Console.WriteLine($"[N] - {nomeNorte}");
        }
        if(local.Leste != null)
        {
            string nomeLeste = (temMapa || local.Leste.FoiVisitado) ? local.Leste.Nome : "??? (Desconhecido)";
            Console.WriteLine($"[L] - {nomeLeste}");
        }
        if(local.Oeste != null)
        {
            string nomeOeste = (temMapa || local.Oeste.FoiVisitado) ? local.Oeste.Nome : "??? (Desconhecido)";
            Console.WriteLine($"[O] - {nomeOeste}");
        }
        if(local.Sul != null)
        {
            string nomeSul = (temMapa || local.Sul.FoiVisitado) ? local.Sul.Nome : "??? (Desconhecido)";
            Console.WriteLine($"[S] - {nomeSul}");
        }
        Console.WriteLine($"[V] Voltar");
    }    
    public bool IrParaOutroLocal()
    {
        MostrarDirecoes(_jogador.LocalAtual);

        while (true)
        {
            Console.Write("\n--> ");
            string entrada = Console.ReadLine() ?? "";
            Console.Write("\n");

            if (string.IsNullOrEmpty(entrada) || !char.IsLetter(entrada[0]))
                {
                    Console.WriteLine("Entrada inválida! Digite apenas letras (sem números ou símbolos).");
                    continue;
                }

            char direcaoEscolhida = char.ToUpper(entrada[0]);

            if(direcaoEscolhida != 'N' && direcaoEscolhida != 'L' && direcaoEscolhida != 'O' && direcaoEscolhida != 'S' && direcaoEscolhida != 'V')
            {
                Console.WriteLine("Direção inválida! Digite apenas N, L, O, S ou V.");

                continue;
            }

            OpcoesDirecao escolhaDirecao = (OpcoesDirecao)direcaoEscolhida;

            switch (escolhaDirecao)
            {
                case OpcoesDirecao.Norte:
                    if(_jogador.LocalAtual.Norte != null)
                    {
                        return TentarEntrarNoLocal(_jogador.LocalAtual.Norte);
                    }

                    Console.WriteLine("Não há caminho ao Norte.\n");

                    break;
                case OpcoesDirecao.Leste:
                    if(_jogador.LocalAtual.Leste != null)
                    {
                        return TentarEntrarNoLocal(_jogador.LocalAtual.Leste);
                    }

                    Console.WriteLine("Não há caminho ao Leste.\n");

                    break;                    
                case OpcoesDirecao.Oeste:
                    if(_jogador.LocalAtual.Oeste != null)
                    {
                        return TentarEntrarNoLocal(_jogador.LocalAtual.Oeste);
                    }
                    Console.WriteLine("Não há caminho ao Oeste.\n");

                    break;
                case OpcoesDirecao.Sul:
                    if(_jogador.LocalAtual.Sul != null)
                    {
                        return TentarEntrarNoLocal(_jogador.LocalAtual.Sul);
                    }
                    Console.WriteLine("Não há caminho ao Sul.\n");

                    break;                
                case OpcoesDirecao.Voltar:
                    Console.WriteLine("Você decidiu permanecer no local atual.");
                    return true;
            }
        }
    } 
    private bool TentarEntrarNoLocal(Local destino)
    {
        Porta? portaDoLocal = destino.PortaTrancada;

        if (portaDoLocal != null && portaDoLocal.ItemNecessario != null && !portaDoLocal.Aberta)
        {
            var itens = _jogador.Inventario.ListarItens();
            bool abriu = false;

            foreach(Item item in itens)
            {
                if(item.tipoItem == portaDoLocal.ItemNecessario.tipoItem)
                {
                    portaDoLocal.MarcarPortaAberta();
                    destino.MarcarPortaAberta();
                    abriu = true;

                    Console.WriteLine($"Com o {item.Nome}, você conseguiu abrir a porta! Agora você tem acesso a {destino.Nome}. Porém, no processo a ferramenta quebrou.");

                    _jogador.Inventario.DescartarItem(item);

                    break;
                }
            }

            if (!abriu)
            {
                Console.WriteLine($"A porta da {destino.Nome} está bloqueada. Você precisa do {portaDoLocal.ItemNecessario.Nome} para abrir.\n\nVocê voltou para o local em que estava anteriormente...\n");
                
                return true;
            }
        }

        _jogador.LocalAtual = destino;

        _jogador.SalaAtual = null;

        _jogador.LocalAtual.MarcarLocalVisitado();

        Console.WriteLine($"\nAtualmente, você está em:\n\n[ {_jogador.LocalAtual.Nome} ]\n");
        Console.WriteLine($"— {_jogador.LocalAtual.Descricao} —\n");

        if (_jogador.LocalAtual.Salas.Count > 0)
        {
            return exploracao.Explorar();
        }

        return true;
    }
    public void EscolherSala()
    {
        if(_jogador.SalaAtual != null)
        {
            Console.WriteLine($"Sala atual: [ {_jogador.SalaAtual.Nome} ]");
            Console.WriteLine($"— {_jogador.SalaAtual.Descricao} —");
        }

        List<Sala> salasDisponiveis = _jogador.LocalAtual.Salas.Where(sala => sala != _jogador.SalaAtual).ToList();

        while (true)
        {   
            Console.WriteLine("Para onde deseja ir?\n"); 

            for(int i = 0; i < salasDisponiveis.Count; i++)
            {
                Sala sala = salasDisponiveis[i];

                if(sala.PortaTrancada != null && !sala.PortaTrancada.Aberta)
                {
                    Console.WriteLine($"[{i + 1}] {sala.Nome} - Trancada");
                }
                else
                {
                    Console.WriteLine($"[{i + 1}] {sala.Nome}");
                }
            }
            Console.WriteLine("[0] Voltar");            

            int escolhaSala = _validacaoInput.OpcaoValidada(salasDisponiveis.Count);            

            if(escolhaSala == 0)
            {
                break;
            }

            Sala salaEscolhida = salasDisponiveis[escolhaSala - 1];

            if(salaEscolhida.PortaTrancada != null && !salaEscolhida.PortaTrancada.Aberta)
            {
                Porta portaAtual = salaEscolhida.PortaTrancada;

                bool ehPortaSalaDeArmas = salaEscolhida.Nome.Equals("Sala de armas", StringComparison.OrdinalIgnoreCase) || (portaAtual.SalaPertencente?.Nome.Equals("Sala de armas", StringComparison.OrdinalIgnoreCase) ?? false);

                if (ehPortaSalaDeArmas && _jogador.MissaoAtual?.Id == rpgMissao.IdMissao.MissaoPolicial)
                {
                    Console.WriteLine("Você não pode abrir essa porta, pois a chave deve ser entregue ao policial Ethan.\n");

                    continue;
                }
                else if (ehPortaSalaDeArmas)
                {
                    Console.WriteLine("Essa sala está trancada.\n");

                    continue;
                }

                List<Chave> chaves = _jogador.Inventario.ListarChaves();

                bool abriuPorta = false;

                foreach(Chave chave in chaves)
                {
                    if(portaAtual.Abrir(chave))
                    {
                        Console.WriteLine("Você consegue abrir a porta.\n");

                        Console.WriteLine($"Agora, você tem acesso a {salaEscolhida.Nome}.\n");

                        portaAtual.MarcarPortaAberta();

                        _jogador.Inventario.DescartarItem(chave);

                        Console.WriteLine($"{chave.Nome} foi descartada.\n");

                        abriuPorta = true;

                        break;
                    }
                }

                if (!abriuPorta && portaAtual.ChaveNecessaria != null)
                {
                    Console.WriteLine($"Você não pode entrar nessa sala sem a {portaAtual.ChaveNecessaria.Nome}.\n");

                    continue;
                }
            }

            bool temChefe = salaEscolhida.Zombies.Any(z => z.ClasseZombie == TipoZombie.Final);

            bool temAntidoto = _jogador.Inventario.ListarConsumiveis().Any(consumivel => consumivel.tipoItem == rpgTipoItem.TipoItem.ConsumivelAntidoto);

            bool tomouAntidoto = _jogador.TomouAntidoto;

            if (temChefe && !tomouAntidoto)
            {
                Console.WriteLine(temAntidoto ? "Você sente que esse é o confronto final. Você carrega o antídoto, mas ainda não o usou." : "Você sente que esse é o confronto final, e você ainda não possui a cura.");
                if (!_jogador.ColeteEquipado)
                {
                    Console.WriteLine("\nSem um colete, essa luta será muito mais difícil.");
                }
                Console.WriteLine("\n[1] Entrar mesmo assim");
                Console.WriteLine("[0] Voltar");

                if (_validacaoInput.OpcaoValidada(1) == 0) continue;                
            }

            _jogador.SalaAtual = salaEscolhida;
            
            Console.WriteLine($"Atualmente, você está em:\n\n[ {_jogador.LocalAtual.Nome} — {_jogador.SalaAtual.Nome} ]\n");
            Console.WriteLine($"— {_jogador.SalaAtual.Descricao} —\n");         
        
            break;
        }                 
    }       
}