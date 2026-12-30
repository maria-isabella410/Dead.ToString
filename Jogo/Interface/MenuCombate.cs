using rpgValidacaoInput;
using rpgJogador;

namespace rpgMenuCombate;

public enum OpcoesCombate
{
    Atacar = 1,
    Defender = 2,
    AbrirInventario = 3,
    EquiparArma = 4,
    Mirar = 5,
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
        Console.WriteLine("O que quer fazer?)\n");
        Console.WriteLine("[1] Atacar");
        Console.WriteLine("[2] Defender");
        Console.WriteLine("[3] Abrir inventário");                
        
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine("[4] Equipar outra arma");

            if(_jogador.ArmaEquipada.Tipo != rpgTipoArma.TipoArma.Faca)
            {
                Console.WriteLine("[5] Mirar");
                Console.WriteLine("[6] Recarregar"); 
            }
        }
        else
        {
            Console.WriteLine("[4] Equipar arma");
        }
        Console.WriteLine("[0] Tentar fugir");
    }
    public OpcoesCombate ReceberOpcao()
    {
        int opcao;

        if(_jogador.ArmaEquipada != null && _jogador.ArmaEquipada.Tipo != rpgTipoArma.TipoArma.Faca)
        {
            opcao = _validacaoInput.OpcaoValidada(6);
        }
        else
        {
            opcao = _validacaoInput.OpcaoValidada(4);
        }

        return (OpcoesCombate)opcao;
    }
}