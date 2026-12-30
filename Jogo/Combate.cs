using rpgArma;
using rpgJogador;
using rpgSerVivo;
using rpgZombie;
using rpgInteracaoInventario;
using rpgTipoZombie;
using rpgItem;
using rpgMapa;
using rpgMenuCombate;
using rpgAcaoZombie;

namespace rpgCombate;

public class Combate
{   
    private readonly Jogador _jogador;
    private readonly Zombie _zombie;
    private readonly Random _random;
    private readonly Mapa _mapa;
    private InteracaoInventario interacaoInventario = null!;
    private MenuCombate menuCombate = null!;
    private bool _defendendo = false;
    private bool _mirando = false;
    private AcaoZombie _intencao = AcaoZombie.Atacar;
    private bool _fase2Anunciada = false;

    public Combate(Jogador jogador, Zombie zombie, Random random, Mapa mapa)
    {
        this._jogador = jogador;
        this._zombie = zombie;
        this._random = random;
        this._mapa = mapa;
    }
    public bool IniciarCombate(bool emboscada = false)
    {
        this.menuCombate = new MenuCombate(_jogador);

        this.interacaoInventario = new InteracaoInventario(_jogador);

        if(emboscada && _jogador.EstaVivo() && _zombie.EstaVivo())
        {
            CorConsole.EscreverLinha("Você não percebeu a tempo — o zombie partiu para cima primeiro!\n", ConsoleColor.Red);

            TurnoZombie(_zombie, _defendendo, _intencao);
        }

        while(_jogador.EstaVivo() && _zombie.EstaVivo())
        {
            if(!_fase2Anunciada && _zombie.ClasseZombie == TipoZombie.Final && _zombie.Vida <= _zombie.VidaMaxima / 2)
            {
                _fase2Anunciada = true;

                CorConsole.EscreverLinha("O zombie solta um rugido ensurdecedor! As veias pulsam mais forte, ele está furioso!\n", ConsoleColor.Yellow);
            }

            _intencao = _zombie.DecidirAcao(_random, _intencao);

            bool fugiu = TurnoJogador();

            if(fugiu)
            {
                CorConsole.EscreverLinha("Você fugiu do combate!\n", ConsoleColor.Green);
                return true;
            }            

            Thread.Sleep(300);

            if (!_zombie.EstaVivo())
            {
                if(_zombie.ClasseZombie == TipoZombie.Final)
                {
                    _jogador.MarcarBossDerrotado();
                    
                    CorConsole.EscreverLinha("[ Você matou o Zombie Final! ]\n", ConsoleColor.Green);
                    CorConsole.EscreverLinha(@"
                    .
                    .
                    .
                    ", ConsoleColor.Green);

                    return true;                
                }
                CorConsole.EscreverLinha("[ Você matou o zombie! ]\n", ConsoleColor.Green);

                Item? loot = _zombie.GerarLoot(_random);

                if(loot != null)
                {
                    bool guardou = _jogador.Inventario.GuardarItem(loot, _jogador);

                    if(guardou) Console.WriteLine($"O zombie deixou cair: [{loot.Nome}] (adicionado ao inventário)\n");
                    else
                    {
                        Console.WriteLine($"O zombie deixou cair [{loot.Nome}], mas seu inventário está cheio. O item continua no chão.\n");

                        if(_jogador.SalaAtual != null) _mapa.AdicionarLootNaSala(loot, _jogador.SalaAtual);
                        else _mapa.AdicionarLootNoLocal(loot, _jogador.LocalAtual);
                    }
                }

                return true;
            }

            TurnoZombie(_zombie, _defendendo, _intencao);

            _defendendo = false;
        }

        return false;
    }

    private void StatusGeral()
    {
        ConsoleColor corHpJogador = Console.ForegroundColor;

        if(_jogador.Vida <= _jogador.VidaMaxima * 0.3) corHpJogador = ConsoleColor.Red;
        else if(_jogador.Vida <= _jogador.VidaMaxima * 0.5) corHpJogador = ConsoleColor.Yellow;
        else corHpJogador = ConsoleColor.Green;

        ConsoleColor corHpZombie = Console.ForegroundColor;

        if(_zombie.Vida <= _zombie.VidaMaxima * 0.3) corHpZombie = ConsoleColor.Red;
        else if(_zombie.Vida <= _zombie.VidaMaxima * 0.5) corHpZombie = ConsoleColor.Yellow;
        else corHpZombie = ConsoleColor.Green;            

        CorConsole.EscreverLinha("= = = = = = = = = = = = = = = = =\n", ConsoleColor.DarkGray);
        CorConsole.EscreverLinha($"[ {_zombie.Tipo} ]\n", ConsoleColor.Yellow);
        CorConsole.EscreverLinha($"Jogador: [{_jogador.Vida} / {_jogador.VidaMaxima}] HP", corHpJogador);
        CorConsole.EscreverLinha($"Zombie: [{_zombie.Vida} / {_zombie.VidaMaxima}] HP", corHpZombie);
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine($"Arma equipada: {_jogador.ArmaEquipada.Nome}");

            if (_jogador.ArmaEquipada.PodeRecarregar())
            {
                Console.WriteLine($"Munição: [{_jogador.ArmaEquipada.Municao} / {_jogador.ArmaEquipada.CapacidadeMunicao}]");    
            }
        }

        if (_intencao == AcaoZombie.Carregar) Console.WriteLine("\n[!] O zombie ergue os braços, mas ainda não vai atacar.");
        else if (_intencao == AcaoZombie.GolpePesado) Console.WriteLine("\n[!] O zombie vai desferir um golpe esmagador no próximo turno!");
        else if (_intencao == AcaoZombie.AtaqueDuplo) Console.WriteLine("\n[!] O zombie vai atacar duas vezes seguidas neste turno!");

        CorConsole.EscreverLinha("\n= = = = = = = = = = = = = = = = =\n", ConsoleColor.DarkGray);
        
    }
    private bool TurnoJogador()
    {
        bool acaoValida = false;

        while (!acaoValida)
        {
            StatusGeral();

            menuCombate.MostrarMenuCombate();

            OpcoesCombate escolhaCombate = menuCombate.ReceberOpcao();

            if(escolhaCombate == 0)
            {
                if(TentarFugir())
                {
                    return true;
                }

                CorConsole.EscreverLinha("Você não conseguiu fugir!\n", ConsoleColor.Red);

                acaoValida = true;

                break;
            }

            switch(escolhaCombate)
            {
                case OpcoesCombate.Atacar:
                    if(_jogador.ArmaEquipada == null)
                    {
                        Console.WriteLine("Você está sem armas equipadas! Escolha 'Equipar Arma' primeiro.\n");

                        break;
                    }
                    if(_jogador.ArmaEquipada.PodeRecarregar() && !_jogador.ArmaEquipada.TemMunicao())
                    {
                        Console.WriteLine("A arma está sem munição! Você precisa recarregar.\n");

                        break;
                    }

                    if (_jogador.ArmaEquipada.PodeRecarregar()) _jogador.ArmaEquipada.GastarMunicao();

                    int chanceEsquivaZombie = Math.Clamp(_zombie.Agilidade - 10, 0, 40);

                    bool zombieEsquivou = !_mirando && _random.Next(100) < chanceEsquivaZombie;

                    if (zombieEsquivou)
                    {
                        Console.WriteLine("O zombie se joga para o lado e desvia do seu ataque!\n");

                        acaoValida = true;

                        break;
                    }

                    int danoCausado = CalcularDano(_jogador.ArmaEquipada, _jogador, _zombie);

                    if (_mirando)
                    {
                        danoCausado = Math.Min(danoCausado * 2, _zombie.Vida);

                        _mirando = false;
                    }

                    _zombie.TomarDano(danoCausado);

                    CorConsole.EscreverLinha(_jogador.ArmaEquipada.ObterDescAtaque(_random) + $", causando {danoCausado} de dano!\n", ConsoleColor.Green);

                    acaoValida = true;

                    break;
                case OpcoesCombate.Defender:
                    _defendendo = true;

                    Console.WriteLine("Você posiciona os braços em sua frente para se preparar para o impacto do próximo ataque.\n");

                    acaoValida = true;

                    break;
                case OpcoesCombate.Mirar:
                    if (_mirando)
                    {
                        Console.WriteLine("Você já está mirando!\n");

                        break;
                    }

                    _mirando = true;

                    CorConsole.EscreverLinha("Você respira fundo e mira com calma. Seu próximo ataque não vai falhar.\n", ConsoleColor.Cyan);

                    acaoValida = true;

                    break;
                case OpcoesCombate.EquiparArma:
                    bool jaTinhaArma = _jogador.ArmaEquipada != null;

                    if(interacaoInventario.EquiparArma())
                    {
                        if(jaTinhaArma) acaoValida = true;
                    }

                    break;
                case OpcoesCombate.Recarregar:
                    if(_jogador.ArmaEquipada != null && _jogador.ArmaEquipada.PodeRecarregar())
                    {
                        if(_jogador.ArmaEquipada.Recarregar(_jogador.Inventario)){
                            acaoValida = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Não é possível recarregar!\n");
                    }

                    break;
                case OpcoesCombate.AbrirInventario:
                    bool tinhaArmaAntesDoInventario = _jogador.ArmaEquipada != null;

                    if (interacaoInventario.AbrirInventario())
                    {
                        bool equipouPrimeiraArma = !tinhaArmaAntesDoInventario && _jogador.ArmaEquipada != null;

                        if(!equipouPrimeiraArma) acaoValida = true;
                    } 

                    break;
            }           
        }

        return false;
    }
    private void TurnoZombie(Zombie zombie, bool jogadordefendendo, AcaoZombie intencao)
    {
        if (intencao == AcaoZombie.Carregar) return;

        int ataques = intencao == AcaoZombie.AtaqueDuplo ? 2 : 1;

        int? golpeDefendido = jogadordefendendo ? _random.Next(ataques) : null;

        if (jogadordefendendo)
        {
            if(ataques == 1) CorConsole.EscreverLinha("Você consegue defender parte do golpe!\n", ConsoleColor.Yellow);
            else CorConsole.EscreverLinha("Você consegue defender apenas um dos golpes!\n", ConsoleColor.Yellow);
        }

        for(int i = 0; i < ataques && _jogador.EstaVivo(); i++)
        {
            int danoTomado = CalcularDano(null, zombie, _jogador);

            if (intencao == AcaoZombie.GolpePesado)
            {
                danoTomado *= 2;

                CorConsole.EscreverLinha("O golpe esmagador do zombie acerta em cheio!\n", ConsoleColor.Yellow);
            }

            if(i == golpeDefendido)
            {
                danoTomado = Math.Max(1, (int)(danoTomado * MultiplicadorDefesa(intencao)));
            }

            _jogador.TomarDano(danoTomado);
            
            CorConsole.EscreverLinha(zombie.ObterDescAtaque(_random) + $", causando {danoTomado} de dano!\n", ConsoleColor.Red);
        }
    }
    
    private double MultiplicadorDefesa(AcaoZombie intencao)
    {
        return intencao == AcaoZombie.Atacar ? 0.5 : 0.25;
    }
    private int CalcularDano(Arma? arma, SerVivo atacante, SerVivo defensor)
    {
        int danoBase = atacante.Ataque;

        if(arma != null)
        {
            int danoDaArma = _random.Next(arma.Dano / 2, arma.Dano + 1);

            danoBase += danoDaArma; 
        }

        //variabilidade de dano para nao ficar estatico
        danoBase += _random.Next(-3, 5);

        danoBase = Math.Max(1, danoBase);

        double reducaoPercentual = Math.Min(0.50, defensor.Defesa * 0.02);

        int danoFinal = (int)Math.Round(danoBase * (1.0 - reducaoPercentual));

        if(danoFinal > defensor.Vida)
        {
            return defensor.Vida;
        }

        return Math.Max(1, danoFinal);
    }
    private bool TentarFugir()
    {
        int chance = 50 + _jogador.Agilidade - _zombie.Agilidade;
        chance = Math.Clamp(chance, 10, 90);

        return _random.Next(100) < chance;
    }    
}