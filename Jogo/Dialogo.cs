namespace rpgDialogo;

public class Dialogo
{
    public string? Saudacao {get; private set;}
    public string? Cumprimento {get; private set;}
    public string? Introducao {get; private set;}
    public string? Historia {get; private set;}
    public string? HistoriaContinuacao {get; private set;}
    public string? Missao {get; private set;}
    public string? DespedidaMissaoAceitada {get; private set;}
    public string? DespedidaMissaoRecusada {get; private set;}
    public string? AgradecimentoMissao {get; private set;}
    public string? MissaoConcluida {get; private set;}

    public Dialogo(string? saudacao, string? cumprimento, string? introducao, string? historia, string? historiacontinuacao, string? missao, string? despedidamissaoaceitada, string? despedidamissaorecusada, string? agrecimentomissao, string? missaococluida)
    {
        this.Saudacao = saudacao;
        this.Cumprimento = cumprimento;
        this.Introducao = introducao;
        this.Historia = historia;
        this.HistoriaContinuacao = historiacontinuacao;
        this.Missao = missao;
        this.DespedidaMissaoAceitada= despedidamissaoaceitada;
        this.DespedidaMissaoRecusada = despedidamissaorecusada;
        this.AgradecimentoMissao = agrecimentomissao;
        this.MissaoConcluida = missaococluida;
    }
}