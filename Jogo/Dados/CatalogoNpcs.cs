using System.Text.Json;
using System.Text.Json.Serialization;
using rpgDialogo;
using rpgMissao;
using rpgNpc;

namespace rpgConteudo;

public class NpcsDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public int Vida {get; set;}
    public int Defesa {get; set;}
    public string Descricao_Fisica {get; set;} = "";
    public Missao? Missao {get; set;} = null;
    public Dialogo Dialogo {get; set;} = null!;
}

public static class CatalogoNpcs
{
    private static readonly Dictionary<string, NpcsDados> _dados = Carregar();

    private static Dictionary<string, NpcsDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "npcs.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } };
        var lista = JsonSerializer.Deserialize<List<NpcsDados>>(texto, options) ?? new();

        return lista.ToDictionary(npc => npc.Id);
    }

    public static Npc Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var npc)) throw new InvalidOperationException($"Npc '{id}' não existe em npcs.json");

        return new Npc(npc.Nome, npc.Vida, npc.Vida, 0, npc.Defesa, 0, npc.Descricao_Fisica, npc.Missao, npc.Dialogo);
    }
}