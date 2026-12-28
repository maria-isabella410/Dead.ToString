using rpgArma;
using rpgChave;
using rpgConsumivel;
using rpgItem;
using rpgMunicao;
using rpgTipoMunicao;
using rpgTipoItem;
using rpgConteudo;

namespace rpgItensDoJogo;

public class ItensDoJogo
{
    //armas
    public static Arma CriaPistola()
    {
        // return new Arma("Pistola", "Uma arma eficiente contra inimigos. (Causa 10 de dano)", 10, TipoArma.Pistola, TipoMunicao.MunicaoPistola, 12, 12, ["Você dispara com a pistola e acerta o peito do zombie", "Você atira com precisão e acerta o rosto do zombie", "Você desfere um disparo rápido com a pistola no tronco do zombie", "Você dispara rapidamente com a pistola e atinge o ombro do zombie", "Você acerta um tiro direto com a pistola no peito do zombie"], null);
        
        return CatalogoArmas.Criar("pistola");
    }
    public static Arma CriaShotgun()
    {
        // return new Arma("Shotgun", "Uma arma poderosa que faz um bom estrago. (Causa 20 de dano)", 20, TipoArma.Shotgun, TipoMunicao.MunicaoShotgun, 8, 8, ["Você dispara a shotgun à queima-roupa e atinge o peito do zombie", "Você atira com a shotgun e joga o zombie para trás com o impacto", "Você puxa o gatilho da shotgun e acerta um tiro pesado no tronco do zombie", "Você acerta um disparo devastador de shotgun no peito do zombie", "Você atira com a shotgun e atinge a lateral do zombie com força total"], null);

        return CatalogoArmas.Criar("shotgun");
    }
    public static Arma CriaFaca()
    {
        // return new Arma("Faca", "Uma arma pequena. (Causa 5 de dano)", 5, TipoArma.Faca, null, null, null, ["Você acerta um golpe seco com a faca na lateral da cabeça do zombie", "Você avança com firmeza e crava a lâmina da faca na testa do zombie", "Você acerta o crânio do zombie com um golpe direto da faca", "Você golpeia o topo da cabeça do zombie com firmeza usando a faca", "Você atinge a têmpora do zombie com um golpe firme da faca"], null);

        return CatalogoArmas.Criar("faca");
    }

    //consumiveis
    public static Consumivel CriaBandagem()
    {
        return CatalogoConsumiveis.Criar("bandagem");
    }
    public static Consumivel CriaKitMed()
    {
        return CatalogoConsumiveis.Criar("kit_medico");
    }
    public static Consumivel CriaSpray()
    {
        return CatalogoConsumiveis.Criar("spray");
    }
    public static Consumivel CriaAgua()
    {
        return CatalogoConsumiveis.Criar("agua");
    }
    public static Consumivel CriaComidaEnlatada()
    {
        return CatalogoConsumiveis.Criar("comida");
    }
    public static Consumivel CriaAntidoto()
    {
        return CatalogoConsumiveis.Criar("antidoto");
    }

    //chaves
    public static Chave CriaChaveSalaDeArmas()
    {
        // return new Chave("Chave da sala de armas", "A chave que o policial Ethan estava procurando.", TipoChave.SalaDeArmas, null);

        return CatalogoChaves.Criar("chave_sala_de_armas");
    }
    public static Chave CriaChaveSalaDeAula()
    {
        //return new Chave("Chave da sala de aula", "A chave que abre as salas de aula da escola.", TipoChave.SalaDeAula, null);

        return CatalogoChaves.Criar("chave_sala_de_aula");
    }
    public static Chave CriaChaveSalaBiblioteca()
    {
        //return new Chave("Chave da biblioteca", "A chave abre a sala de arquivos confidenciais da biblioteca.", TipoChave.SalaBiblioteca, null);

        return CatalogoChaves.Criar("chave_sala_de_arquivos");
    }
    public static Chave CriaChaveEstoqueHospital()
    {
       // return new Chave("Chave do estoque do hospital", "A chave que abre a sala de estoque do hospital.", TipoChave.EstoqueHospital, null);

       return CatalogoChaves.Criar("chave_estoque_hospital");
    }
    public static Chave CriaChaveAreaExperimentos()
    {
       // return new Chave("Chave do hall do laboratório", "A chave que dá acesso à área restritas do laboratório.", TipoChave.Laboratorio, null);

       return CatalogoChaves.Criar("chave_area_de_experimentos_laboratorio");
    }
    
    //itens comuns
    public static Item CriaMapaDaCidade()
    {
        // return new Item("Mapa da cidade", "Explorar a cidade se torna uma tarefa mais fácil. (Não ocupa espaço no inventário)", TipoItem.Mapa, null);

        return CatalogoItensEspeciais.Criar("mapa");
    }
    public static Item CriaMochila()
    {
        //return new Item("Mochila", "Permite carregar um número maior de itens.", TipoItem.Mochila, null);

        return CatalogoItensEspeciais.Criar("mochhila");
    }
    public static Item CriaPeDeCabra()
    {
        //return new Item("Pé de cabra", "Portas emperradas não serão mais um problema.", TipoItem.PeDeCabra, null);

        return CatalogoItensEspeciais.Criar("pe_de_cabra");
    }
    public static Item CriaColete()
    {
       // return new Item("Colete balístico", "Graças ao material resistente, os ataques têm menos efeito.", TipoItem.Colete, null);

       return CatalogoItensEspeciais.Criar("colete");
    }

    //munição
    public static Municao CriaMunicaoPistola()
    {
        //return new Municao("Munição de pistola", "Um pente com 12 balas.", TipoMunicao.MunicaoPistola, 12, null);

        return CatalogoMunicoes.Criar("municao_pistola");
    }
    public static Municao CriaMunicaoShotgun()
    {
        //return new Municao("Munição de shotgun", "8 cartuchos.", TipoMunicao.MunicaoShotgun, 8, null);

        return CatalogoMunicoes.Criar("municao_shotgun");
    }

    //itens de missao
    public static Item CriaDiario()
    {
        // return new Item("Diário do Mark", "Onde o parceiro do cientista Freddie escreveu todas as descobertas sobre o vírus.", TipoItem.Diario,"=== CADERNO DE CAMPO — MARK ===\n\nDia 14 — O vazamento pela rede de esgoto saiu completamente do controle.\nO componente de reanimação que testávamos nas cobaias não foi projetado para se espalhar desse jeito, e agora o pânico está em todo lugar:\no hospital entrou em colapso, a delegacia caiu e até quem tentou se abrigar perdeu a cabeça com o passar dos dias.\n\nFreddie acha que basta isolar a fórmula de reversão, mas ele pulou a parte mais crítica dos testes.\nSem o equilíbrio exato entre o agente neutralizador e o catalisador — anotado apenas nas minhas últimas medições — a mistura perde estabilidade e não reverte os efeitos.\n\nDeixei o passo a passo completo e as proporções exatas no fim deste caderno. Quem tiver isso em mãos sabe exatamente como montar o antídoto sem errar a mão.\n");

        return CatalogoItensEspeciais.Criar("diario");
    }
    public static Item CriaCaixaBandagens()
    {
    //    return new Item("Caixa de bandagens", "Uma caixa com 3 bandagens. Que sorte.", TipoItem.CaixaBandagem, null);

        return CatalogoItensEspeciais.Criar("caixa_de_bandagens");
    }
}