using rpgJogador;

namespace rpgStatusFinal;

public class StatusFinal
{
    private readonly Jogador _jogador;

    public StatusFinal(Jogador jogador)
    {
        this._jogador = jogador;
    }
    public void MostrarStatus()
    {
        string textoMissoesConcluidas = _jogador.MissoesConcluidas.Count == 0 ? "Não há missões concluídas" : string.Join(", ", _jogador.MissoesConcluidas.Select(missao => $"< {missao.NomeDaMissao} >"));

        ConsoleColor corFinal = Console.ForegroundColor;

        string final = "";

        if (_jogador.EncerrouPeloMenu)
        {
            final = "Indefinido — Abandonado";

            corFinal = ConsoleColor.Yellow;
        } 
        else if (!_jogador.EstaVivo())
        {
            final = "Ruim";

            corFinal = ConsoleColor.Red;
        }
        else if(_jogador.MatouBoss && _jogador.TomouAntidoto)
        {
            final = "Bom";

            corFinal = ConsoleColor.Cyan;
        } 
        else
        {
            final = "Ruim";

            corFinal = ConsoleColor.Red;
        }
        Console.WriteLine($"Jogador: {_jogador.Nome}" );
        Console.WriteLine(_jogador.Vida == 0 ? $"HP Final: [{_jogador.Vida} / {_jogador.VidaMaxima}] — MORTO —" : $"HP Final: [{_jogador.Vida} / {_jogador.VidaMaxima}]");
        Console.WriteLine($"Missões concluidas: {_jogador.MissoesConcluidas.Count}");
        CorConsole.EscreverLinha($"Final: {final}", corFinal);
    }
}