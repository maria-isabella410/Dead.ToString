using System.Text.Json;
using System.Text.Json.Serialization;
using rpgConsumivel;
using rpgTipoItem;

namespace rpgConteudo;

public class ConsumivelDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public int Cura {get; set;}
    public TipoItem Tipo {get; set;}
}

public static class CatalogoConsumiveis
{
    private static readonly Dictionary<string, ConsumivelDados> _dados = Carregar();

    private static Dictionary<string, ConsumivelDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "consumiveis.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() }  };
        var lista = JsonSerializer.Deserialize<List<ConsumivelDados>>(texto, options) ?? new();

        return lista.ToDictionary(consumivel => consumivel.Id, StringComparer.OrdinalIgnoreCase);
    }

    public static Consumivel Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var consumivel)) throw new InvalidOperationException($"Consumível '{id}' não existe em consumiveis.json");

        return new Consumivel(consumivel.Nome, $"{consumivel.Descricao} (Cura {consumivel.Cura} HP)", consumivel.Tipo, consumivel.Cura, null);
    }
}