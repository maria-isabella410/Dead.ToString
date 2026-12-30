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
    public string? Local_Pertencente {get; set;}
    public string? Sala_Pertencente {get; set;}
    public string? Chave_Necessaria {get; set;}
    public string? Item_Necessario {get; set;}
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

        return lista.ToDictionary(porta => porta.Id, StringComparer.OrdinalIgnoreCase);
    }

    public static PortasDados ObterDados(string id)
    {
        if (!_dados.TryGetValue(id, out var dados)) throw new InvalidOperationException($"Porta '{id}' não existe em portas.json");

        return dados;
    }

    public static Porta Criar(string id, Local? localPertencente, Sala? salaPertencente)
    {
        var dados = ObterDados(id);

        Chave? chave = null;

        if(!string.IsNullOrWhiteSpace(dados.Chave_Necessaria)) chave = CatalogoChaves.Criar(dados.Chave_Necessaria);

        Item? item = null;

        if(!string.IsNullOrWhiteSpace(dados.Item_Necessario)) item = CatalogoItensEspeciais.Criar(dados.Item_Necessario);

        return new Porta(localPertencente, salaPertencente, chave, item);
    }
}