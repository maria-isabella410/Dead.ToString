using System.Text.Json;
using System.Text.Json.Serialization;
using rpgChave;
using rpgTipoChave;

namespace rpgConteudo;

public class ChavesDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public TipoChave Tipo {get; set;}
}

public static class CatalogoChaves
{
    private static readonly Dictionary<string, ChavesDados> _dados = Carregar();

    private static Dictionary<string, ChavesDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "chaves.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() }  };
        var lista = JsonSerializer.Deserialize<List<ChavesDados>>(texto, options) ?? new();

        return lista.ToDictionary(chave => chave.Id, StringComparer.OrdinalIgnoreCase);
    }

    public static Chave Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var chave)) throw new InvalidOperationException($"Chave '{id}' não existe em chaves.json");

        return new Chave(chave.Nome, chave.Descricao, chave.Tipo, null);
    }
}