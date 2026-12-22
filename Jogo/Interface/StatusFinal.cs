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

        string final = "";
        
        if(_jogador.EncerrouPeloMenu) final = "Indefinido — Abandonado";
        else if (!_jogador.EstaVivo()) final = "Ruim";
        else if(_jogador.MatouBoss && _jogador.TomouAntidoto) final = "Bom";
        else final = "Ruim";

        Console.WriteLine($"Jogador: {_jogador.Nome}" );
        Console.WriteLine(_jogador.Vida == 0 ? $"HP Final: [{_jogador.Vida} / {_jogador.VidaMaxima}] — MORTO —" : $"HP Final: [{_jogador.Vida} / {_jogador.VidaMaxima}]");
        Console.WriteLine($"Missões concluidas: {_jogador.MissoesConcluidas.Count}");
        Console.WriteLine($"Final: {final}");
    }        
}