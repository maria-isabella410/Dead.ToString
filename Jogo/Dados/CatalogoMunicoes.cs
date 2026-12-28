using System.Text.Json;
using rpgMunicao;
using rpgTipoMunicao;

namespace rpgConteudo;

public class MunicoesDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public TipoMunicao Tipo {get; set;}
    public int Quantidade {get; set;}
}

public static class CatalogoMunicoes
{
    private static readonly Dictionary<string, MunicoesDados> _dados = Carregar();

    private static Dictionary<string, MunicoesDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "municoes.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var lista = JsonSerializer.Deserialize<List<MunicoesDados>>(texto, options) ?? new();

        return lista.ToDictionary(municao => municao.Id);
    }

    public static Municao Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var municao)) throw new InvalidOperationException($"Munição '{id}' não existe em municoes.json");

        return new Municao(municao.Nome, municao.Descricao, municao.Tipo, municao.Quantidade, null);
    }
}