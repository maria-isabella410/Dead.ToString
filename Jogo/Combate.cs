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

    public Combate(Jogador jogador, Zombie zombie, Random random, Mapa mapa)
    {
        this._jogador = jogador;
        this._zombie = zombie;
        this._random = random;
        this._mapa = mapa;
    }
    public bool IniciarCombate(bool emboscada = false)
    {  
        AcaoZombie intencao = AcaoZombie.Atacar;

        this.menuCombate = new MenuCombate(_jogador);

        this.interacaoInventario = new InteracaoInventario(_jogador);

        if(emboscada && _jogador.EstaVivo() && _zombie.EstaVivo())
        {
            Console.WriteLine("Você não percebeu a tempo — o zombie partiu para cima primeiro!\n");

            TurnoZombie(_zombie, _defendendo, intencao);
        }

        while(_jogador.EstaVivo() && _zombie.EstaVivo())
        {
            bool fugiu = TurnoJogador();

            if(fugiu)
            {
                Console.WriteLine("\nVocê fugiu do combate!\n");
                return true;
            }

            intencao = _zombie.DecidirAcao(_random, intencao);

            if (intencao == AcaoZombie.Carregar) Console.WriteLine("O zombie ergue os braços, mas ainda não vai atacar.");
            else if (intencao == AcaoZombie.GolpePesado) Console.WriteLine("O zombie vai desferir um golpe esmagador nesse turno!");

            Thread.Sleep(300);

            if (!_zombie.EstaVivo())
            {
                if(_zombie.ClasseZombie == TipoZombie.Final)
                {
                    _jogador.MarcarBossDerrotado();
                    
                    Console.WriteLine("Você matou o Zombie Final!");

                    return true;                
                }
                Console.WriteLine("Você matou o zombie!\n");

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

            TurnoZombie(_zombie, _defendendo, intencao);
        }

        return false;
    }

    private void StatusGeral()
    {
        Console.WriteLine("= = = = = = = = = = = = = = = = =\n");
        Console.WriteLine($"Jogador: [{_jogador.Vida} / {_jogador.VidaMaxima}] HP");
        Console.WriteLine($"Zombie: [{_zombie.Vida} / {_zombie.VidaMaxima}] HP");
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine($"Arma equipada: {_jogador.ArmaEquipada.Nome}");

            if (_jogador.ArmaEquipada.PodeRecarregar())
            {
                Console.WriteLine($"Munição: [{_jogador.ArmaEquipada.Municao} / {_jogador.ArmaEquipada.CapacidadeMunicao}]");    
            }
        }
        Console.WriteLine("\n= = = = = = = = = = = = = = = = =\n");
        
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

                Console.WriteLine("Você não conseguiu fugir!\n");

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

                    int chanceEsquiva = Math.Clamp(_zombie.Agilidade - 10, 0, 40);

                    //terminar dps a questao da chance de esquiva e a questao da mira

                    int danoCausado = CalcularDano(_jogador.ArmaEquipada, _jogador, _zombie);

                    _zombie.TomarDano(danoCausado);

                    Console.WriteLine(_jogador.ArmaEquipada.ObterDescAtaque(_random) + $", causando {danoCausado} de dano!\n");

                    acaoValida = true;

                    break;
                case OpcoesCombate.Defender:
                    _defendendo = true;

                    break;
                case OpcoesCombate.Mirar:
                    _mirando = true;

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

        int danoTomado = CalcularDano(null, _zombie, _jogador);

        if (intencao == AcaoZombie.GolpePesado) danoTomado *= 2;

        if (jogadordefendendo) danoTomado = danoTomado / 2;

        _jogador.TomarDano(danoTomado);

        Console.WriteLine(zombie.ObterDescAtaque(_random) + $", causando {danoTomado} de dano!\n");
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