using rpgValidacaoInput;
using rpgJogador;

namespace rpgMenuCombate;

public enum OpcoesCombate
{
    Atacar = 1,
    Defender = 2,
    Mirar = 3,
    AbrirInventario = 4,
    EquiparArma = 5,
    Recarregar = 6,
}
public class MenuCombate
{
    private readonly Jogador _jogador;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    
    public MenuCombate(Jogador jogador)
    {
        this._jogador = jogador;
    }

    public void MostrarMenuCombate()
    {
        Console.WriteLine("O que quer fazer? (0 para Fugir)\n");
        Console.WriteLine("[1] Atacar");
        Console.WriteLine("[2] Defender");
        Console.WriteLine("[3] Mirar");                
        Console.WriteLine("[4] Abrir inventário");
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine("[5] Equipar outra arma");
            Console.WriteLine("[6] Recarregar");            
        }
        else
        {
            Console.WriteLine("[5] Equipar arma");
        }
        Console.WriteLine("[0] Tentar fugir");
    }
    public OpcoesCombate ReceberOpcao()
    {
        int opcao;

        if(_jogador.ArmaEquipada != null)
        {
            opcao = _validacaoInput.OpcaoValidada(6);
        }
        else
        {
            opcao = _validacaoInput.OpcaoValidada(5);
        }

        return (OpcoesCombate)opcao;
    }
}