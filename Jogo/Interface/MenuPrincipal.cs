using rpgJogador;
using rpgMapa;
using rpgValidacaoInput;

namespace rpgMenuPrincipal;

public enum OpcoesMenu
{
    Explorar = 1,
    AbrirMapa = 2,
    AbrirInventario = 3,
    VerificarStatus = 4,
    IrParaOutroLocal = 5,
    EncerrarJogo = 0
}
public class MenuPrincipal
{
    private readonly Jogador _jogador;
    private readonly Mapa _mapa;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    
    public MenuPrincipal(Jogador jogador, Mapa mapa)
    {
        this._jogador = jogador;
        this._mapa = mapa;
    }
    public void MostrarMenuPrincipal()
    {
        Console.WriteLine("O que quer fazer?\n");
        Console.WriteLine("[1] Explorar");
        Console.WriteLine("[2] Abrir mapa");
        Console.WriteLine("[3] Abrir inventário");
        Console.WriteLine("[4] Verificar status");
        Console.WriteLine("[5] Ir para outro local");
        Console.WriteLine("[0] Encerrar jogo (GAME OVER)");
    }
    public OpcoesMenu ReceberOpcao()
    {
        int opcao = _validacaoInput.OpcaoValidada(5);

        return (OpcoesMenu)opcao;
    }
    public void AbrirMapa()
    {
        if (!_jogador.ContemMapa) CorConsole.EscreverLinha("Você não tem o mapa da cidade!\n", ConsoleColor.Red);
        else _mapa.MostrarMapa(_jogador);

    }
}