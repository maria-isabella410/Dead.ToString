using System.Text.Json;
using System.Text.Json.Serialization;
using rpgItem;
using rpgMissao;

namespace rpgConteudo;

public class MissoesDados
{
    public IdMissao Id {get; set;}
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public string? Item_Necessario {get; set;}
    public string? Recompensa {get; set;}
}

public static class CatalogoMissoes
{
    private static readonly Dictionary<IdMissao, MissoesDados> _dados = Carregar();

    private static Dictionary<IdMissao, MissoesDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "missoes.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } };
        var lista = JsonSerializer.Deserialize<List<MissoesDados>>(texto, options) ?? new();

        return lista.ToDictionary(missao => missao.Id);
    }

    public static Missao Criar(IdMissao id)
    {
        if(!_dados.TryGetValue(id, out var missao)) throw new InvalidOperationException($"Missão '{id}' não existe em missoes.json");

        Item? itemNecessario = null;

        if(!string.IsNullOrWhiteSpace(missao.Item_Necessario)) itemNecessario = CriarItem(missao.Item_Necessario);

        Item? recompensa = null;

        if(!string.IsNullOrWhiteSpace(missao.Recompensa)) recompensa = CriarItem(missao.Recompensa);

        return new Missao(missao.Id, missao.Nome, missao.Descricao, itemNecessario, recompensa);
    }

    private static Item CriarItem(string id)
    {
        try { return CatalogoConsumiveis.Criar(id); }
        catch (InvalidOperationException) { }

        try { return CatalogoItensEspeciais.Criar(id); }
        catch (InvalidOperationException) { }

        try { return CatalogoChaves.Criar(id); }
        catch (InvalidOperationException) { }

        try { return CatalogoArmas.Criar(id); }
        catch (InvalidOperationException) { }

        try { return CatalogoMunicoes.Criar(id); }
        catch (InvalidOperationException) { }

        throw new InvalidOperationException($"Item '{id}' não foi encontrado em nenhum catálogo.");
    }   
}