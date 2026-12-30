using rpgExploracao;
using rpgInteracaoInventario;
using rpgJogador;
using rpgMapa;
using rpgMenuPrincipal;
using rpgNavegacao;
using rpgStatusDisplay;
using rpgStatusFinal;

namespace rpgJogo;

public class Jogo
{
    private Jogador Jogador = null!;
    private bool emExecucao; 
    private Mapa Mapa = null!;
    private Random random = new Random();
    private MenuPrincipal menuPrincipal = null!;
    private Exploracao exploracao = null!;
    private InteracaoInventario interacaoInventario = null!;
    private StatusDisplay statusDisplay = null!;
    private Navegacao navegacao = null!;
    private StatusFinal statusFinal = null!;
    public void Iniciar()
    {
        emExecucao = true;

        Mapa = new Mapa(random);

        Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - -\n");
        Console.WriteLine("Olá, jogador! Seja bem-vindo(a) ao << Dead.Tostring() >> !\n");
        Console.WriteLine("Durante essa jornada, qual será seu nome?\n");

        string nomeJogador;

        while (true)
        {
            var corAnterior = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.Write("--> ");
            nomeJogador = Console.ReadLine() ?? "";

            Console.ForegroundColor = corAnterior;

            if (string.IsNullOrWhiteSpace(nomeJogador))
            {
                CorConsole.EscreverLinha("\nO nome não pode estar vazio! Tente novamente.\n", ConsoleColor.Red);
                continue;
            }

            bool nomeValido = true;

            foreach(char caractere in nomeJogador)
            {
                if(!char.IsLetter(caractere) && !char.IsWhiteSpace(caractere))
                {
                    nomeValido = false;
                    break;
                }
            }

            if(nomeValido) break;

            CorConsole.EscreverLinha("\nNome inválido! Utilize apenas letras (sem números ou símbolos). Tente novamente.\n", ConsoleColor.Red);
        }

        Jogador = new Jogador(70, 70, 15, 10, 25, null, nomeJogador, Mapa.ruaPrincipal, null);

        menuPrincipal = new MenuPrincipal(Jogador, Mapa);
        interacaoInventario = new InteracaoInventario(Jogador);
        statusDisplay = new StatusDisplay(Jogador);
        navegacao = new Navegacao(Jogador, random);
        statusFinal = new StatusFinal(Jogador);
        exploracao = new Exploracao(Jogador, random, Mapa);

        navegacao.DefinirExploracao(exploracao);
        exploracao.DefinirNavegacao(navegacao);

        Introducao(Jogador);

        while (emExecucao)
        {
            if(Jogador.MatouBoss)
            {
                emExecucao = false;
                break;                
            }

            menuPrincipal.MostrarMenuPrincipal();

            OpcoesMenu escolha = menuPrincipal.ReceberOpcao();

            switch (escolha)
            {
                case OpcoesMenu.Explorar:
                    bool jogadorVivo = exploracao.Explorar();

                    if (!jogadorVivo || Jogador.MatouBoss) emExecucao = false;
    
                break;

                case OpcoesMenu.AbrirMapa:
                    menuPrincipal.AbrirMapa();
                break;
                    
                case OpcoesMenu.AbrirInventario:
                    interacaoInventario.AbrirInventario();
                break;

                case OpcoesMenu.VerificarStatus:
                    statusDisplay.MostrarStatus();
                break;

                case OpcoesMenu.IrParaOutroLocal:
                    if (!navegacao.IrParaOutroLocal() || Jogador.MatouBoss) emExecucao = false;
                break;

                case OpcoesMenu.EncerrarJogo:
                    Jogador.MarcarEncerrouPeloMenu();

                    emExecucao = false;
                break;         
            }
        }

        Encerrar();

        return;
    }

    public void Introducao(Jogador Jogador)
    {       
        CorConsole.EscreverLinha("\n= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = =", ConsoleColor.DarkGray); 
        Console.WriteLine("\nO mundo como conhecíamos acabou...");
        Console.WriteLine("Mortos-vivos tomaram as ruas da cidade, devorando todas as pessoas que encontravam!");
        Console.WriteLine("Algumas pessoas conseguiram escapar e se esconderam em abrigos improvisados, mas os recursos são escassos e as ruas são perigosas...");
        Console.WriteLine($"Você, {Jogador.Nome}, é uma dessas pessoas. Você sobreviveu até aqui, porém, mais do que sobreviver, você quer descobrir o que causou tudo isso e como resolver!");
        Console.WriteLine("Busque recursos, ajude outros sobreviventes, encontre respostas e, claro, sobreviva.");
        CorConsole.EscreverLinha("\n= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = =", ConsoleColor.DarkGray); 

        Mapa.MostrarLocalAtual(Jogador);
    }
    public void Encerrar()
    {
        if (!Jogador.EstaVivo())
        {
            CorConsole.EscreverLinha("Você não sobreviveu...\n", ConsoleColor.Red);
            CorConsole.EscreverLinha("- - - - - - - -\n", ConsoleColor.Red);
            CorConsole.EscreverLinha("[ GAME OVER ]\n", ConsoleColor.Red);
            CorConsole.EscreverLinha("- - - - - - - -\n", ConsoleColor.Red);            
        }
        else if(Jogador.MatouBoss && Jogador.TomouAntidoto)
        {
            Console.WriteLine("\n- - - - - - - - - - - - - - - - - - - - - - - - - -");
            Console.WriteLine($"\nEntão você chegou até o final, {Jogador.Nome}!\n\nParabéns! Você concluiu o jogo pelo final bom.\n\nVocê conseguiu a cura e tem uma nova expectativa de vida.\n\nAos poucos, conforme o mundo vai se ajeitando, você estará presente para testemunhar a humanidade se reerguer.\n");
            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - -\n");            
        }
        else if(Jogador.MatouBoss && !Jogador.TomouAntidoto)
        {
            Console.WriteLine("\n- - - - - - - - - - - - - - - - - - - - - - - - - -");
            Console.WriteLine($"\nEntão você chegou até o final, {Jogador.Nome}!\n\nVocê conseguiu derrotar o chefão... mas será que foi o suficiente?\n\nSem uma cura, não há esperança de dias melhores.\n\nEspero que você sobreviva ao menos mais alguns dias.\n\nÉ como dizem, certo? Um dia após o outro...\n");
            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - -\n");
        }

        Console.WriteLine("— Status Final —\n");
        
        statusFinal.MostrarStatus();

        CorConsole.EscreverLinha("\n[ Obrigada por jogar Dead.ToString!! ]\n\n[ Jogo finalizado... ]\n", ConsoleColor.Magenta);
    }
}