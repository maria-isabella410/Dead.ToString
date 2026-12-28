using rpgMissao;
using rpgItensDoJogo;
using rpgConteudo;

namespace rpgMissoesDoJogo;

public class MissoesDoJogo
{
    public static Missao CriaMissaoPolicial()
    {
        //return new Missao(IdMissao.MissaoPolicial, "'Abra a sala de armas'", "Você deve encontrar a chave da sala de armas. Provavelmente está na sala dos armários. Encontre a chave, traga-a para o policial Ethan e você ganhará uma arma como agradecimento.\n\n[ Recompensa: Shotgun ]", ItensDoJogo.CriaChaveSalaDeArmas(), ItensDoJogo.CriaShotgun());

        return CatalogoMissoes.Criar(IdMissao.MissaoPolicial);
    }
    public static Missao CriaMissaoEnfermeira()
    {
        //return new Missao(IdMissao.MissaoEnfermeira, "'Traga-me bandagens'", "Você deve entregar uma caixa de bandagens para a enfermeira Grace, assim ela poderá tratar seus ferimentos.\n\n[ Recompensa: Cura completa ]", ItensDoJogo.CriaCaixaBandagens(), null);

        return CatalogoMissoes.Criar(IdMissao.MissaoEnfermeira);
    }
    public static Missao CriaMissaoCientista()
    {
        //return new Missao(IdMissao.MissaoCientista, "'Encontre o diário perdido'", "Você deve ir até a biblioteca e encontrar o diário de anotações do Mark, colega de Freddie. Se trouxer o que ele precisa, ele poderá finalizar a criação do antídoto.\n\n[ Recompensa: Antídoto (+30 de vida máxima) ]", ItensDoJogo.CriaDiario(), ItensDoJogo.CriaAntidoto());

        return CatalogoMissoes.Criar(IdMissao.MissaoCientista);
    }
    public static Missao CriaMissaoPadre()
    {
        //return new Missao(IdMissao.MissaoPadre, "'Billy está desaparecido'", "Você deve ir até a floresta e encontrar Billy, o cachorrinho do padre John. Se conseguir trazê-lo bem, será recompensado com um dos suprimentos que o padre tem guardado.\n\n[ Recompensa: Comida enlatada ]", null, ItensDoJogo.CriaComidaEnlatada());

        return CatalogoMissoes.Criar(IdMissao.MissaoPadre);
    }
    public static Missao CriaMissaoProfessora()
    {
        //return new Missao(IdMissao.MissaoProfessora, "'Mary está sozinha'", "Você deve buscar na escola a aluna Mary, que se perdeu durante o surto. Ela está trancada em uma sala, mas a professora Sarah não consegue ir até lá porque há muitos zombies no caminho.\nEncontre Mary e avise a professora Sarah que ela está bem.\n\n[ Recompensa: Kit médico ]", null, ItensDoJogo.CriaKitMed());

        return CatalogoMissoes.Criar(IdMissao.MissaoProfessora);
    }

}