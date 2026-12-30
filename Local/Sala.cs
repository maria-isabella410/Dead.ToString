using rpgPorta;
using rpgLocal;
using rpgItem;
using rpgNpc;
using rpgZombie;

namespace rpgSala;

public class Sala
{
    public string Nome {get; private set;}
    public string Descricao {get; private set;}
    public Local LocalPertencente {get; private set;}
    public Porta? PortaTrancada {get; private set;}
    public List<Item> Itens {get; private set;}
    public List<Npc> Npcs {get; private set;}
    public List<Zombie> Zombies {get; private set;}    

    public Sala(string nome, string descricao, Local localpertencente, Porta? portatrancada)
    {
        this.Nome = nome;
        this.Descricao = descricao;
        this.LocalPertencente = localpertencente;
        this.PortaTrancada = portatrancada;

        Itens = new List<Item>();
        Npcs = new List<Npc>();
        Zombies = new List<Zombie>();
    }
    public void AdicionarItem(Item item)
    {
        Itens.Add(item);
    }
    public void AdicionarNpc(Npc npc)
    {
        Npcs.Add(npc);
    }  
    public void AdicionarZombie(Zombie zombie)
    {
        Zombies.Add(zombie);
    }
    public void AdicionarPorta(Porta porta)
    {
        PortaTrancada = porta;
    }
}