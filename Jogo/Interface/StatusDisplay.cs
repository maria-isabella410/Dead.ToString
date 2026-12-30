using rpgJogador;

namespace rpgStatusDisplay;

public class StatusDisplay
{
    private readonly Jogador _jogador;

    public StatusDisplay(Jogador jogador)
    {
        this._jogador = jogador;
    }
    public void MostrarStatus()
    {
        ConsoleColor corHp = Console.ForegroundColor;

        if(_jogador.Vida <= _jogador.VidaMaxima * 0.3) corHp = ConsoleColor.Red;
        else if(_jogador.Vida <= _jogador.VidaMaxima * 0.5) corHp = ConsoleColor.Yellow;
        else corHp = ConsoleColor.White;

        string textoMissoesConcluidas = _jogador.MissoesConcluidas.Count == 0 ? "Não há missões concluídas" : string.Join(", ", _jogador.MissoesConcluidas.Select(missao => $"< {missao.NomeDaMissao} >"));

        CorConsole.EscreverLinha("\n= = = = = = = = = = = = = = = = = = = = = = =\n", ConsoleColor.DarkGray);
        Console.WriteLine($"Jogador: {_jogador.Nome}" );
        Console.Write("HP: ");
        CorConsole.Escrever($"[{_jogador.Vida} / {_jogador.VidaMaxima}]", corHp);
        Console.WriteLine($"\nAtaque: {_jogador.Ataque}");
        Console.WriteLine($"Defesa: {_jogador.Defesa}");
        Console.WriteLine($"Agilidade: {_jogador.Agilidade}");
        if(_jogador.MissaoAtual != null)
        {
            Console.WriteLine($"Missão atual: {_jogador.MissaoAtual.NomeDaMissao}");
        }
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine($"Arma equipada: {_jogador.ArmaEquipada.Nome}");
            if(_jogador.ArmaEquipada.PodeRecarregar())
            {
                Console.WriteLine($"Munição: [{_jogador.ArmaEquipada.Municao} / {_jogador.ArmaEquipada.CapacidadeMunicao}]"); 
            }
        }
        Console.WriteLine($"Missões concluidas: {textoMissoesConcluidas}");  
        CorConsole.EscreverLinha("\n= = = = = = = = = = = = = = = = = = = = = = =\n", ConsoleColor.DarkGray);
    }    
}