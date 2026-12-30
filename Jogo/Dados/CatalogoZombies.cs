using System.Text.Json;
using System.Text.Json.Serialization;
using rpgTipoZombie;
using rpgZombie;

namespace rpgConteudo;

public class ZombiesDados
{
    public string Id {get; set;} = "";
    public int Vida {get; set;}
    public int Ataque {get; set;}
    public int Defesa {get; set;}
    public int Agilidade {get; set;}
    public string Descricao_Fisica {get; set;} = "";
    public TipoZombie Classe {get; set;}
    public string Tipo {get; set;} = "";
    public List<string> Descricoes_Ataque {get; set;} = new();
}

public static class CatalogoZombies
{
    private static readonly Dictionary<string, ZombiesDados> _dados = Carregar();

    private static Dictionary<string, ZombiesDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "zombies.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } };
        var lista = JsonSerializer.Deserialize<List<ZombiesDados>>(texto, options) ?? new();

        return lista.ToDictionary(zombie => zombie.Id, StringComparer.OrdinalIgnoreCase);
    }

    public static Zombie Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var zombie)) throw new InvalidOperationException($"Zombie '{id}' não existe em zombies.json");

        return new Zombie(zombie.Vida, zombie.Vida, zombie.Ataque, zombie.Defesa, zombie.Agilidade, zombie.Descricao_Fisica, zombie.Classe, zombie.Tipo, zombie.Descricoes_Ataque);
    }
}