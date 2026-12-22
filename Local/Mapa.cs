using rpgLocal;
using rpgNpcsDoJogo;
using rpgItensDoJogo;
using rpgZombiesDoJogo;
using rpgJogador;
using rpgSalasDoJogo;
using rpgPortasDoJogo;
using rpgItem;
using rpgSala;

namespace rpgMapa;

public class Mapa
{
    public List<Local> Locais {get; set;}
    public Local ruaPrincipal {get; private set;} = null!;
    public Local mercado {get; private set;} = null!;
    public Local igreja {get; private set;} = null!;
    public Local casaAbandonada {get; private set;} = null!;
    public Local hospital {get; private set;} = null!;
    public Local delegacia {get; private set;} = null!;
    public Local postoDeGasolina {get; private set;} = null!;
    public Local escola {get; private set;} = null!;
    public Local floresta {get; private set;} = null!;
    public Local biblioteca {get; private set;} = null!;
    public Local laboratorio {get; private set;} = null!;
    private SalasDoJogo salasDoJogo = null!;
    private Random random {get; set;}

    public Mapa(Random random)
    {
        Locais = new List<Local>();
        this.random = random;

        CriaLocais();
        ConectarLocais();
        AdicionarItens();
        AdicionarNpcs();
        AdicionarZombies();

        salasDoJogo = new SalasDoJogo(this, random);
    }
    private bool Chance(int porcentagem)
    {
        return random.Next(100) < porcentagem;
    }

    private void CriaLocais()
    {
     //locais
        ruaPrincipal = new Local("Rua principal", "A rua que conecta os principais pontos da cidade", null);
        mercado = new Local("Mercado", "Um mercado todo bagunçado, aparentemente foi para onde muitas pessoas vieram no início do surto. Talvez você encontre coisas úteis aqui", null);
        igreja = new Local("Igreja", "Uma igreja local, mas está toda ensanguentada e com as janelas quebradas. Deve ter sido um abrigo no início do surto", null);
        casaAbandonada = new Local("Casa Abandonada", "Uma casa velha e quebrada, mas nas situações atuais, pode ser um bom abrigo. Ou não", null);
        hospital = new Local("Hospital", "Um grande hospital que ajudou muitos feridos no início do surto e suportou por muito tempo. Mas até mesmo as coisas boas têm seu fim", null);
        delegacia = new Local("Delegacia", "A delegacia municipal, parece relativamente segura, com as janelas blindadas e ainda intactas. Talvez você encontre armas e munição", null);
        postoDeGasolina = new Local("Posto de Gasolina", "Um posto de gasolina pequeno com uma lojinha de conveniencia. Tome cuidado por onde esbarra, pois há muitos carros abandonados e os alarmes podem soar", null);
        escola = new Local("Escola", "Uma escola estadual, sempre vivida com crianças. Mas hoje, os portões estão abertos e há diversos corpos no pátio. Talvez você encontre algum sobrevivente", null);
        floresta = new Local("Floresta", "Uma grande floresta na extremidade da cidade. É uma boa rota de fuga, mas saiba onde você está, pois é fácil se perder", null);
        biblioteca = new Local("Biblioteca", "A biblioteca central da cidade, com diversas enciclopédias. Talvez você descubra algo interessante nos livros", null);
        laboratorio = new Local("Laboratório", "O laboratório federal, onde os principais estudos eram feitos. O que ele guarda pode mudar tudo", null);

        Locais.Add(ruaPrincipal);
        Locais.Add(mercado);
        Locais.Add(igreja);
        Locais.Add(floresta);
        Locais.Add(casaAbandonada);
        Locais.Add(hospital);
        Locais.Add(delegacia);
        Locais.Add(postoDeGasolina);   
        Locais.Add(escola);
        Locais.Add(biblioteca);
        Locais.Add(laboratorio);

        casaAbandonada.AdicionarPortaTrancada(PortasDoJogo.CriaPortaCasaAbandonada(casaAbandonada));
    }
    private void ConectarLocais()
    {
        //futuramente adicionar parametros no metodo para ser mais otimizado, mas no momento vai ficar assim especialmente para melhor visualização da logica do mapa :)

        //floresta
        floresta.Sul = igreja;

        //igreja
        igreja.Norte = floresta;
        igreja.Sul = ruaPrincipal;

        //rua principal
        ruaPrincipal.Norte = igreja;
        ruaPrincipal.Sul = delegacia;
        ruaPrincipal.Leste = escola;
        ruaPrincipal.Oeste = mercado;

        //mercado
        mercado.Leste = ruaPrincipal;
        mercado.Sul = casaAbandonada;

        //delegacia
        delegacia.Norte = ruaPrincipal;
        delegacia.Sul = postoDeGasolina;

        //escola
        escola.Oeste = ruaPrincipal;
        escola.Sul = biblioteca;

        //casa abandonada
        casaAbandonada.Norte = mercado;
        casaAbandonada.Leste = hospital;
        
        //posto de gasolina
        postoDeGasolina.Norte = delegacia;
        postoDeGasolina.Sul = hospital;

        //biblioteca
        biblioteca.Norte = escola;
        biblioteca.Oeste = hospital;

        //hospital
        hospital.Norte = postoDeGasolina;
        hospital.Sul = laboratorio;
        hospital.Leste = biblioteca;
        hospital.Oeste = casaAbandonada;

        //laboratorio
        laboratorio.Norte = hospital;
    }
    private void AdicionarItens()
    {
        //floresta
        floresta.AdicionarItem(ItensDoJogo.CriaMunicaoPistola());

        if (Chance(35))
        {
            floresta.AdicionarItem(ItensDoJogo.CriaAgua());
        }
        if (Chance(25))
        {
            floresta.AdicionarItem(ItensDoJogo.CriaBandagem());
        }
        

        //rua principal
        ruaPrincipal.AdicionarItem(ItensDoJogo.CriaAgua());
        ruaPrincipal.AdicionarItem(ItensDoJogo.CriaBandagem());
        ruaPrincipal.AdicionarItem(ItensDoJogo.CriaFaca());

        //PARA TESTES:
        ruaPrincipal.AdicionarItem(ItensDoJogo.CriaShotgun());
        ruaPrincipal.AdicionarItem(ItensDoJogo.CriaColete());
        ruaPrincipal.AdicionarItem(ItensDoJogo.CriaPistola());
        ruaPrincipal.AdicionarItem(ItensDoJogo.CriaAntidoto());

        if (Chance(50))
        {
            ruaPrincipal.AdicionarItem(ItensDoJogo.CriaComidaEnlatada());
        }
        if (Chance(30))
        {
            ruaPrincipal.AdicionarItem(ItensDoJogo.CriaMunicaoPistola());
        }
    }
    private void AdicionarNpcs()
    {
        floresta.AdicionarNpc(NpcsDoJogo.CriaCachorro());        
    }
    private void AdicionarZombies()
    {
        //rua principal
        // ruaPrincipal.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());

        //PARA TESTES:
        ruaPrincipal.AdicionarZombie(ZombiesDoJogo.CriaZombieFinal());        

        //floresta
        floresta.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());

        if(Chance(20))
        {
            floresta.AdicionarZombie(ZombiesDoJogo.CriaZombieJumper());
        }        
    }
    public void MostrarMapa()
    {
        Console.WriteLine(@"
                           Floresta
                              │
                              │
                           Igreja
                              │
                              │
                    Rua Principal
                    /     │      \
                   /      │       \
            Mercado   Delegacia   Escola
               │          │          │
               │      Posto de       │
               │      Gasolina       │
               │          │          │
        Casa Abandonada   │     Biblioteca
               │          │          │
               └────── Hospital ─────┘
                          │
                          │
                     Laboratório
        ");
    }
    public void MostrarLocalAtual(Jogador jogador)
    {
        Console.WriteLine($"\nAtualmente, você está em:\n\n[ {jogador.LocalAtual.Nome} ]\n");
        Console.WriteLine($"— {jogador.LocalAtual.Descricao} —\n");
    }
    public void LiberarDiarioCientista()
    {
        salasDoJogo?.LiberarDiarioMissaoCientista();
    }
    public void AdicionarLootNoLocal(Item item, Local local)
    {
        local.AdicionarItem(item);
    }
    public void AdicionarLootNaSala(Item item, Sala sala)
    {
        sala.AdicionarItens(item);
    }
}