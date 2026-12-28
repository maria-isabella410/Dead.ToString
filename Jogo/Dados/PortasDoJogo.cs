using rpgPorta;
using rpgSala;
using rpgConteudo;
using rpgLocal;

namespace rpgPortasDoJogo;

public class PortasDoJogo
{
    public static Porta CriaPortaSalaDeArmas(Sala sala)
    {
        // return new Porta(null, sala, ItensDoJogo.CriaChaveSalaDeArmas(), null);

        return CatalogoPortas.Criar("porta_sala_de_armas");
    }
    public static Porta CriaPortaSalaDeAula(Sala sala)
    {
        //return new Porta(null, sala, ItensDoJogo.CriaChaveSalaDeAula(), null);

        return CatalogoPortas.Criar("porta_sala_de_aula");
    }
    public static Porta CriaPortaSalaArquivos(Sala sala)
    {
        //return new Porta(null, sala, ItensDoJogo.CriaChaveSalaBiblioteca(), null);

        return CatalogoPortas.Criar("porta_sala_de_arquivos");
    }
    public static Porta CriaPortaEstoqueHospital(Sala sala)
    {
        //return new Porta(null, sala, ItensDoJogo.CriaChaveEstoqueHospital(), null);

        return CatalogoPortas.Criar("porta_estoque_do_hospital");
    }
    public static Porta CriaPortaAreaExperimentos(Sala sala)
    {
        //return new Porta(null, sala, ItensDoJogo.CriaChaveAreaExperimentos(), null);

        return CatalogoPortas.Criar("porta_area_de_experimentos");
    }
    public static Porta CriaPortaCasaAbandonada(Local local)
    {
        //return new Porta(local, null, null, ItensDoJogo.CriaPeDeCabra());

        return CatalogoPortas.Criar("porta_da_casa_abandonada");
    }

}