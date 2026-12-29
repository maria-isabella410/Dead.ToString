using System.Collections;
using rpgItem;
using rpgNpc;
using rpgPorta;
using rpgSala;
using rpgZombie;

namespace rpgLocal;

public class Local
{
    public string Nome {get; private set;}
    public string Descricao {get; private set;}
    public bool FoiVisitado { get; private set; } = false;
    public Local? Norte {get; set;}
    public Local? Sul {get; set;}
    public Local? Leste {get; set;}
    public Local? Oeste {get; set;}
    public List<Sala> Salas {get; private set;}
    public List<Item> Itens {get; private set;}
    public List<Npc> Npcs {get; private set;}
    public List<Zombie> Zombies {get; private set;}
    public Porta? PortaTrancada {get; private set;}
    public bool PortaAberta {get; private set;} = false;

    public Local(string nome, string descricao, Porta? portatrancada)
    {
        this.Nome = nome;
        this.Descricao = descricao;
        this.PortaTrancada = portatrancada;
        
        Itens = new List<Item>();
        Npcs = new List<Npc>();
        Zombies = new List<Zombie>();
        Salas = new List<Sala>();
    }
    public void MarcarLocalVisitado()
    {
        this.FoiVisitado = true;
    }
    public void AdicionarPorta(Porta porta)
    {
        this.PortaTrancada = porta;
    }
    public void MarcarPortaAberta()
    {
        this.PortaAberta = true;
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
    public void AdicionarSala(Sala sala)
    {
        Salas.Add(sala);
    }
    public void AdicionarSaida(string direcao, Local destino)
    {
        switch (direcao.ToLower())
        {
            case "norte":
                this.Norte = destino;
                break;
            case "sul":
                this.Sul = destino;
                break;
            case "leste":
                this.Leste = destino;
                break;
            case "oeste":
                this.Oeste = destino;
                break;
        }
    }
}