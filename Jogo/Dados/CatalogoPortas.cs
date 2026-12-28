using System.Text.Json;
using rpgLocal;
using rpgPorta;
using rpgTipoChave;
using rpgSala;
using rpgChave;
using rpgItem;

namespace rpgConteudo;

public class PortasDados
{
    public string Id {get; set;} = "";
    public Local? Local_Pertencente {get; set;}
    public Sala? Sala_Pertencente {get; set;}
    public Chave? Chave_Necessaria {get; set;}
    public Item? Item_Necessario {get; set;}
}

public static class CatalogoPortas
{
    private static readonly Dictionary<string, PortasDados> _dados = Carregar();

    private static Dictionary<string, PortasDados> Carregar()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "portas.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var lista = JsonSerializer.Deserialize<List<PortasDados>>(texto, options) ?? new();

        return lista.ToDictionary(porta => porta.Id);
    }

    public static Porta Criar(string id)
    {
        if(!_dados.TryGetValue(id, out var porta)) throw new InvalidOperationException($"Porta '{id}' não existe em portas.json");

        return new Porta(porta.Local_Pertencente, porta.Sala_Pertencente, porta.Chave_Necessaria, porta.Item_Necessario);
    }
}