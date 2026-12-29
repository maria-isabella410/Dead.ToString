using System.Text.Json;
using System.Text.Json.Serialization;
using rpgArma;
using rpgTipoArma;
using rpgTipoMunicao;

namespace rpgConteudo;

public class ArmasDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public int Dano {get; set;}
    public TipoArma Tipo {get; set;}
    public TipoMunicao? Tipo_Municao {get; set;}
    public int? Capacidade_Municao {get; set;}
    public List<string> Descricoes_Ataque {get; set;} = new();
}

public static class CatalogoArmas
{
    private static readonly Dictionary<string, ArmasDados> _dados = Carregar();

    private static Dictionary<string, ArmasDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "armas.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() }  };
        var lista = JsonSerializer.Deserialize<List<ArmasDados>>(texto, options) ?? new();

        return lista.ToDictionary(arma => arma.Id, StringComparer.OrdinalIgnoreCase);
    }

    public static Arma Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var arma)) throw new InvalidOperationException($"Arma '{id}' não existe em armas.json");

        return new Arma(arma.Nome, $"{arma.Descricao} ({arma.Dano} de dano)", arma.Dano, arma.Tipo, arma.Tipo_Municao, arma.Capacidade_Municao, arma.Capacidade_Municao, arma.Descricoes_Ataque, null);
    }
}