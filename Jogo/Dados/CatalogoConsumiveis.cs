using System.Data;
using System.Runtime.CompilerServices;
using System.Text.Json;
using rpgConsumivel;
using rpgTipoItem;

namespace rpgConteudo;

public class ConsumivelDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public int Cura {get; set;}
}

public static class CatalogoDeConsumiveis
{
    private static readonly Dictionary<string, ConsumivelDados> _dados = Carregar();

    private static Dictionary<string, ConsumivelDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "consumiveis.json");
        string texto = File.ReadAllText(path);

        var opcoes = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var lista = JsonSerializer.Deserialize<List<ConsumivelDados>>(texto, opcoes) ?? new();

        return lista.ToDictionary(item => item.Id);
    }

    public static Consumivel Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var item)) throw new InvalidOperationException($"Consumível '{id}' não existe em consumiveis.json");

        return new Consumivel(item.Nome, $"{item.Descricao} (Cura {item.Cura} HP)", TipoItem.ConsumivelGeral, item.Cura, null);
    }
}