using rpgPorta;
using rpgSala;
using rpgItensDoJogo;
using rpgLocal;

namespace rpgPortasDoJogo;

public class PortasDoJogo
{
    public static Porta CriaPortaSalaDeArmas(Sala sala)
    {
        return new Porta(null, sala, ItensDoJogo.CriaChaveSalaDeArmas(), null);
    }
    public static Porta CriaPortaSalaDeAula(Sala sala)
    {
        return new Porta(null, sala, ItensDoJogo.CriaChaveSalaDeAula(), null);
    }
    public static Porta CriaPortaSalaArquivos(Sala sala)
    {
        return new Porta(null, sala, ItensDoJogo.CriaChaveSalaBiblioteca(), null);
    }
    public static Porta CriaPortaEstoqueHospital(Sala sala)
    {
        return new Porta(null, sala, ItensDoJogo.CriaChaveEstoqueHospital(), null);
    }
    public static Porta CriaPortaAreaExperimentos(Sala sala)
    {
        return new Porta(null, sala, ItensDoJogo.CriaChaveAreaExperimentos(), null);
    }
    public static Porta CriaPortaCasaAbandonada(Local local)
    {
        return new Porta(local, null, null, ItensDoJogo.CriaPeDeCabra());
    }

}