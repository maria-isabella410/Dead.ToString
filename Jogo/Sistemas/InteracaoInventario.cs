using rpgJogador;
using rpgItem;
using rpgArma;
using rpgConsumivel;
using rpgMenuInventario;
using rpgValidacaoInput;

namespace rpgInteracaoInventario;

public class InteracaoInventario
{
    private readonly Jogador _jogador;
    private MenuInventario menuInventario;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();

    public InteracaoInventario(Jogador jogador)
    {
        this._jogador = jogador;
        menuInventario = new MenuInventario(jogador);
    }
    public bool EquiparArma()
    {
        while (true)
        {                                   
            List<Arma> armas = _jogador.Inventario.ListarArmas();

            if(armas.Count == 0)
            {
                Console.WriteLine("Você não possui armas em seu inventário.\n");

                return false;
            }

            if(_jogador.ArmaEquipada != null)
            {
                bool mesmaArmaEquipada = armas.Contains(_jogador.ArmaEquipada);
                if(mesmaArmaEquipada && armas.Count == 1)
                {
                    Console.WriteLine("Sua única arma já está equipada!\n");

                    return false;
                }
            }

            for(int i = 0; i < armas.Count; i++)
            {
                Console.WriteLine($"— {i + 1} — {armas[i].Nome}");
            }

            Console.WriteLine("\nQual arma deseja equipar? (0 para Voltar)");

            int opcaoArma = _validacaoInput.OpcaoValidada(armas.Count);

            if(opcaoArma == 0)
            {
                return false;
            }

            if(_jogador.ArmaEquipada != null)
            {
                if(armas[opcaoArma - 1] == _jogador.ArmaEquipada)
                {
                    Console.WriteLine("Essa arma já está equipada!\n");

                    return false;
                }
            }            

            _jogador.Inventario.EquiparArma(armas[opcaoArma - 1], _jogador);

            if(_jogador.ArmaEquipada != null)
            {
                return true;
            }             
        }

    }
    public bool AbrirInventario()
    {
        ConsoleColor corInventario = _jogador.Inventario.EspacosOcupados == _jogador.Inventario.Capacidade ? ConsoleColor.Red : ConsoleColor.Cyan;

        ConsoleColor corHp = Console.ForegroundColor;

        if(_jogador.Vida <= _jogador.VidaMaxima * 0.3) corHp = ConsoleColor.Red;
        else if(_jogador.Vida <= _jogador.VidaMaxima * 0.5) corHp = ConsoleColor.Yellow;
        else corHp = ConsoleColor.Green;

        while (true)
        {   
            var itens = _jogador.Inventario.ListarItens(); 

            CorConsole.EscreverLinha($"Inventário: [{_jogador.Inventario.EspacosOcupados} / {_jogador.Inventario.Capacidade}]\n", corInventario);

            if(itens.Count == 0)
            {
                Console.WriteLine("Você não possui itens em seu inventário.\n");

                return false;
            }

            for(int i = 0; i < itens.Count; i++)
            {
                Console.WriteLine($"— {i + 1} — {itens[i].Nome}");
            }
            Console.Write("\n");

            menuInventario.MostrarMenuInventario();

            OpcoesInventario escolha = menuInventario.ReceberOpcao();
            
            if(escolha == 0)
            {
                return false;
            }

            switch (escolha)
            {
                case OpcoesInventario.InspecionarItem:
                    for(int i = 0; i < itens.Count; i++)
                    {
                        Console.WriteLine($"— {i + 1} — {itens[i].Nome}");
                    }

                    Console.WriteLine("\nQual item deseja inspecionar? (0 para Voltar)");

                    int idInspecao = _validacaoInput.OpcaoValidada(itens.Count);

                    if(idInspecao == 0) break;

                    if(_jogador.Inventario.InspecionarItem(itens[idInspecao - 1]))
                    {
                        Console.WriteLine("[1] Ler diário");
                        Console.WriteLine("[0] Voltar");

                        int querLer = _validacaoInput.OpcaoValidada(1);

                        if(querLer == 0) break;

                        Console.WriteLine(itens[idInspecao - 1].TextoDiario);

                        break;
                    }

                    break;
                case OpcoesInventario.ConsumirItem:
                    List<Consumivel> consumiveis = _jogador.Inventario.ListarConsumiveis();
                    
                    if(consumiveis.Count == 0)
                    {
                        Console.WriteLine("Você não possui nenhum consumível em seu inventário.\n");
                        
                        break;
                    }
                    
                    bool contemAntidoto = false;

                    foreach(Consumivel consumivel in consumiveis)
                    {
                        if(consumivel.tipoItem == rpgTipoItem.TipoItem.ConsumivelAntidoto)
                        {
                            contemAntidoto = true;
                        }
                    }

                    if (_jogador.Vida == _jogador.VidaMaxima && !contemAntidoto)
                    {
                        Console.WriteLine("Sua vida está cheia, você não precisa consumir nenhum item.\n");

                        break;
                    }
                    
                    if (_jogador.Vida == _jogador.VidaMaxima && contemAntidoto)
                    {
                        Console.WriteLine("Sua vida está cheia, mas você ainda pode usar o antidoto.\n");
                    }

                    CorConsole.EscreverLinha($"Vida atual: [{_jogador.Vida} / {_jogador.VidaMaxima}]\n", corHp);

                    for(int i = 0; i < consumiveis.Count; i++)
                    {
                        Console.WriteLine($"— {i + 1} — {consumiveis[i].Nome}");
                    }

                    Console.WriteLine("\nQual item deseja consumir? (0 para Voltar)");

                    int escolhaConsumivel = _validacaoInput.OpcaoValidada(consumiveis.Count);

                    if(escolhaConsumivel == 0)
                    {
                        break;
                    }

                    Consumivel consumivelEscolhido = consumiveis[escolhaConsumivel - 1];
                    bool ehAntidoto = consumivelEscolhido.tipoItem == rpgTipoItem.TipoItem.ConsumivelAntidoto;
                    Item? antidoto = null;

                    if(ehAntidoto) antidoto = consumivelEscolhido;

                    if (!ehAntidoto && _jogador.Vida == _jogador.VidaMaxima)
                    {
                        Console.WriteLine("\nSua vida está cheia, você não precisa consumir esse item agora.\n");
                        break;
                    }

                    if (ehAntidoto && antidoto != null)
                    {
                        int vidaMaximaAnterior = _jogador.VidaMaxima;
                        
                        _jogador.TomarAntidoto();
                        _jogador.AumentarVidaMaxima(30);
                        _jogador.MaximizarVida();

                        // Console.WriteLine("Você injeta o antídoto. Um calor percorre seu corpo, a febre some e você sente que agora é imune.");
                        // Console.WriteLine($"\nVida máxima: [{vidaMaximaAnterior}] -> [{_jogador.VidaMaxima}]");
                        // Console.WriteLine($"\nVida atual: [{_jogador.Vida} / {_jogador.VidaMaxima}]\n");
                        CorConsole.EscreverLinha("Você injeta o antídoto. Um calor percorre seu corpo, a febre some e você sente que agora é imune.", ConsoleColor.Cyan);
                        CorConsole.EscreverLinha($"\nVida máxima: [{vidaMaximaAnterior}] -> [{_jogador.VidaMaxima}]", ConsoleColor.Cyan);
                        CorConsole.EscreverLinha($"\nVida atual: [{_jogador.Vida} / {_jogador.VidaMaxima}]\n", ConsoleColor.Cyan);                        

                        _jogador.Inventario.DescartarItem(antidoto);

                        return true;          
                    }

                    int vidaRecuperada = _jogador.SeCurar(consumivelEscolhido);
                    _jogador.Inventario.DescartarItem(consumivelEscolhido);

                    // Console.WriteLine($"Você consumiu: {consumivelEscolhido.Nome} (+{vidaRecuperada} HP!)");
                    CorConsole.EscreverLinha($"Você consumiu: {consumivelEscolhido.Nome} (+{vidaRecuperada} HP!)", ConsoleColor.Green);
                    CorConsole.EscreverLinha($"\nVida atual: [{_jogador.Vida} / {_jogador.VidaMaxima}]\n", ConsoleColor.Green);

                    return true;
                case OpcoesInventario.DescartarItem:
                    for(int i = 0; i < itens.Count; i++)
                    {
                        Console.WriteLine($"— {i + 1} — {itens[i].Nome}");
                    }

                    Console.WriteLine("\nQual item deseja descartar? (0 para Voltar)");

                    int idDescarte = _validacaoInput.OpcaoValidada(itens.Count);

                    if(idDescarte == 0)
                    {
                        break;
                    }
                    
                    Item item = itens[idDescarte - 1];

                    bool ehItemImportante = item.tipoItem is rpgTipoItem.TipoItem.Chave
                    or rpgTipoItem.TipoItem.Diario
                    or rpgTipoItem.TipoItem.ConsumivelAntidoto
                    or rpgTipoItem.TipoItem.CaixaBandagem
                    or rpgTipoItem.TipoItem.PeDeCabra;

                    if (ehItemImportante)
                    {
                        // Console.WriteLine("Esse item é importante demais para ser descartado.\n");
                        CorConsole.EscreverLinha("Esse item é importante demais para ser descartado.\n", ConsoleColor.Yellow);
                        break;
                    }

                    _jogador.Inventario.DescartarItem(item);

                    CorConsole.EscreverLinha($"O item {item.Nome} foi descartado!", ConsoleColor.Yellow);
                    
                    CorConsole.EscreverLinha($"\nInventário: [{_jogador.Inventario.EspacosOcupados} / {_jogador.Inventario.Capacidade}]\n", corInventario);

                    return false;
                case OpcoesInventario.EquiparArma:
                    if (EquiparArma())
                    {
                        return true;
                    }

                    break;
                    
                case OpcoesInventario.DesequiparArma:
                    if(_jogador.ArmaEquipada == null)
                    {
                        Console.WriteLine("Não é possível desequipar uma arma, pois você não está empunhando nenhuma.\n");

                        return false;
                    }
                    _jogador.DesequiparArma();

                    Console.WriteLine("Você desequipou sua arma.\n");
                    return true;
            }           
        }
        
    }    
}