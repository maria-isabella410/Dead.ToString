using System.Text.Json;
using rpgLocal;
using rpgSala;
using rpgItem;
using rpgZombie;

namespace rpgConteudo;

public class MapaDados
{
    public List<LocalDados> Locais {get; set;} = new();
}

public class LocalDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public string? Porta_Trancada {get; set;}
    public Dictionary<string, string> Saidas { get; set; } = new();
    public List<SalaDados>? Salas { get; set; }
    public List<SpawnDados> Itens { get; set; } = new();
    public List<SpawnDados> Zombies { get; set; } = new();
    public List<string> Npcs { get; set; } = new();
}

public class SalaDados
{
    public string Id {get; set;} = "";
    public string Nome {get; set;} = "";
    public string Descricao {get; set;} = "";
    public string? Porta_Trancada {get; set;}
    public List<SpawnDados> Itens { get; set; } = new();
    public List<SpawnDados> Zombies { get; set; } = new();
    public List<string> Npcs { get; set; } = new();
}

public class SpawnDados
{
    public string Id {get; set;} = "";
    public int Chance {get; set;}
}

public static class CatalogoMapa
{
    public static (Dictionary<string, Local> Locais, Dictionary<string, Sala> Salas) CarregarMapa(Random random)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Conteudo", "mapa.json");
        string texto = File.ReadAllText(path);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var mapaDados = JsonSerializer.Deserialize<MapaDados>(texto, options) ?? new();

        var locais = new Dictionary<string, Local>(StringComparer.OrdinalIgnoreCase);
        var salas = new Dictionary<string, Sala>(StringComparer.OrdinalIgnoreCase);

        foreach (var localDados in mapaDados.Locais)
        {
            var local = new Local(localDados.Nome, localDados.Descricao, null);
            locais[localDados.Id] = local;

            if(localDados.Salas is null) continue;

            foreach (var salaDados in localDados.Salas)
            {
                var sala = new Sala(salaDados.Nome, salaDados.Descricao, local, null);
                salas[salaDados.Id] = sala;

                local.AdicionarSala(sala);

                if (!string.IsNullOrWhiteSpace(salaDados.Porta_Trancada))
                {
                    var porta = CatalogoPortas.Criar(salaDados.Porta_Trancada, local, sala);

                    sala.AdicionarPorta(porta);
                }

                foreach (var spawn in salaDados.Itens)
                {
                    if(random.Next(1, 101) <= spawn.Chance)
                    {
                        Item item = CriarItem(spawn.Id);
                        
                        sala.AdicionarItem(item);
                    }
                }

                foreach (var spawn in salaDados.Zombies)
                {
                    if(random.Next(1, 101) <= spawn.Chance)
                    {
                        Zombie zombie = CatalogoZombies.Criar(spawn.Id);

                        sala.AdicionarZombie(zombie);
                    }
                }

                foreach (var npcId in salaDados.Npcs)
                {   
                    var npc = CatalogoNpcs.Criar(npcId);

                    sala.AdicionarNpc(npc);
                }
            }
        }

        foreach (var localDados in mapaDados.Locais)
        {
            var localAtual = locais[localDados.Id];

            foreach (var (direcao, idDestino) in localDados.Saidas)
            {
                if (!locais.TryGetValue(idDestino, out var destino)) throw new InvalidOperationException($"Saida '{idDestino} do local '{localDados.Id}' não existe.");

                localAtual.AdicionarSaida(direcao, destino);
            }
        }

        foreach (var localDados in mapaDados.Locais)
        {
            var local = locais[localDados.Id];

            if (!string.IsNullOrWhiteSpace(localDados.Porta_Trancada))
            {
                var porta = CatalogoPortas.Criar(localDados.Porta_Trancada, local, null);

                local.AdicionarPorta(porta);
            }

            foreach (var spawn in localDados.Itens)
            {
                if(random.Next(1, 101) <= spawn.Chance)
                {
                    Item item = CriarItem(spawn.Id);
                    
                    local.AdicionarItem(item);
                }
            }

            foreach (var spawn in localDados.Zombies)
            {
                if(random.Next(1, 101) <= spawn.Chance)
                {
                    Zombie zombie = CatalogoZombies.Criar(spawn.Id);

                    local.AdicionarZombie(zombie);
                }
            }

            foreach (var npcId in localDados.Npcs)
            {   
                var npc = CatalogoNpcs.Criar(npcId);

                local.AdicionarNpc(npc);
            }
        }

        return (locais, salas);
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