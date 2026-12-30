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
    public IdMissao? Missao {get; set;} = null;
    public DialogoDados? Dialogo {get; set;} = null!;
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

        return lista.ToDictionary(npc => npc.Id, StringComparer.OrdinalIgnoreCase);
    }
    public static NpcsDados ObterDados(string id)
    {
        if (!_dados.TryGetValue(id, out var npc))
            throw new InvalidOperationException($"Npc '{id}' não existe em npcs.json");

        return npc;
    }

    public static Npc Criar(string id)
    {
        var npc = ObterDados(id);

        Missao? missao = null;

        if(npc.Missao.HasValue) missao = CatalogoMissoes.Criar(npc.Missao.Value);

        var d = npc.Dialogo;

        if(d is not null)
        {
           var dialogo = new Dialogo(d.Saudacao, d.Cumprimento, d.Introducao, d.Historia, d.Historia_Continuacao, d.Missao, d.Despedida_Missao_Aceitada, d.Despedida_Missao_Recusada, d.Agradecimento_Missao, d.Missao_Concluida); 

           return new Npc(npc.Nome, npc.Vida, npc.Vida, 0, npc.Defesa, 0, npc.Descricao_Fisica, missao, dialogo);
        }
    
        return new Npc(npc.Nome, npc.Vida, npc.Vida, 0, npc.Defesa, 0, npc.Descricao_Fisica, missao, null);
    }
}