using System.Text.Json;
using System.Text.Json.Serialization;
using rpgItem;
using rpgTipoItem;

namespace rpgConteudo;

public class ItensEspeciaisDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public TipoItem Tipo {get; set;}
}

public static class CatalogoItensEspeciais
{
    private static readonly Dictionary<string, ItensEspeciaisDados> _dados = Carregar();

    private static Dictionary<string, ItensEspeciaisDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "itens_especiais.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() }  };
        var lista = JsonSerializer.Deserialize<List<ItensEspeciaisDados>>(texto, options) ?? new();

        return lista.ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);
    }

    public static Item Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var item)) throw new InvalidOperationException($"Item '{id}' não existe em itens_especiais.json");

        return new Item(item.Nome, item.Descricao, item.Tipo, null);
    }
}