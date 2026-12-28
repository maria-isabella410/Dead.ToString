using rpgMissoesDoJogo;
using rpgNpc;
using rpgDialogo;
using rpgConteudo;

namespace rpgNpcsDoJogo;

public class NpcsDoJogo
{
    public static Npc CriaPolicial()
    {
        // Dialogo dialogo = new Dialogo("Ah, que bom ver outra pessoa viva!", "Sou o policial Ethan. Qual é seu nome?", "Bom te conhecer, {nome}!", "O caos tomou conta depois que um zombie conseguiu entrar na delegacia e todos morreram...\nQuero dizer, todos menos eu.\nVi colegas e amigos sendo mortos... foi horrível.", null, "Sim! Preciso pegar mais munição na sala de armas, mas o Robert estava com a chave e nunca mais o vi...\nA única coisa que sei é que ele tinha ido encher o tanque no posto de gasolina.\nTraga a chave da sala de armas para mim e eu te dou uma arma.", "Estou contando com você, {nome}.", "Ah, isso é uma pena. Nós dois poderíamos sair ganhando...\n", "Mandou bem! Agora posso recarregar minhas armas e você ganha uma shotgun novinha...\nBom trabalho, {nome}!", "Obrigado por ter me ajudado com a sala de armas.");

        // return new Npc("Ethan", 120, 120, 0, 40, 0, "Você vê um homem alto, com cabelos meio grisalhos e um corpo atlético.\nMesmo manchado de sangue, é possível identificar o uniforme policial surrado.\nOs olhos fundos demonstram o cansaço.\n\nVocê quer falar com ele?\n", MissoesDoJogo.CriaMissaoPolicial(), dialogo);

        return CatalogoNpcs.Criar("policial");
    }
    public static Npc CriaCientista()
    {
        // Dialogo dialogo = new Dialogo("Heya! Algo vivo andando? Faz tempo que não vejo isso!", "Sou o cientista Freddie e talvez eu saiba como resolver todo esse caos...\nE quem é você?", "Ótimo te conhecer, {nome}! Tenho muita sorte de você ter aparecido, você pode me ajudar com algo.", "No início de tudo, o laboratório foi o grande culpado de tudo, diziam que nossos testes criaram os mortos-vivos...\nE, embora não estejam totalmente errados, a culpa não foi completamente nossa!\nEstávamos desenvolvendo um componente para reanimação de corpos de cobaias...\nMas algo aconteceu e o componente saiu do espaço de contenção e se espalhou pela rede de esgoto, contaminando a maior parte da população...\n", "Mas escute, em contrapartida, eu posso desenvolver uma cura e assim podemos voltar a - quase - toda a normalidade de antes!\nFazer os mortos-vivos se tornarem vivos de novo.\nSei que estou soando como um maluco, mas confie em mim, eu sei o que estou fazendo!\nEu criei isso e posso destruir!", "Sim! Preciso das anotações do meu colega - descanse em paz Mark - pois só ele sabe o jeito certo de misturar os componentes para criar o antidoto.\nVá até a biblioteca e encontre o diário dele e me traga, assim podemos salvar o mundo juntos.\nMas só o antídoto não basta: a cobaia original, o primeiro infectado, ainda está na sala de experimentos aqui no laboratório.\nEnquanto ela existir, o componente continua se espalhando. Primeiro o diário, depois a gente decide como acabar com ela.", "Hehe, sabia que podia contar com você, {nome}!\nVocê será o grande herói que salvou o mundo, e talvez eu seja preso...\nMas resolvemos isso depois! A prioridade é fazermos o antidoto!", "Eeh? Você está literalmente deixando o mundo morrer...\nRecusar ajudar um cientista a desenvolver uma cura parece pior do que ser o cientista que destruiu o mundo.\nIsso até me faz sentir menos culpado. Boa sorte na sua - curta - jornada...\n", "Heeya! Você encontrou o diário! Agora, mãos a obra!\nVocê vai me ajudar a misturar tudo, {nome}!", "O antídoto está com você. A chave da sala de experimentos está aqui na sala de segurança.\nTome o antídoto antes de entrar e leve tudo que puder carregar: eu vi o que aquilo faz com quem entra mal equipado.");

        // return new Npc("Freddie", 100, 100, 0, 20, 0, "Você vê um homem esguio, com cabelos escuros emaranhados e os óculos com apenas uma das lentes presentes na armação.\nSó de olhar para ele, percebe que não está em suas plenas faculdades mentais.\nContrariando o bom senso...\n\nVocê quer falar com ele?\n", MissoesDoJogo.CriaMissaoCientista(), dialogo);

        return CatalogoNpcs.Criar("cientista");
    }
    public static Npc CriaPadre()
    {
        // Dialogo dialogo = new Dialogo("Espera, não me mate! Sou o padre dessa igreja!", " Sou o padre John! Bom ver que existem mais sobreviventes... qual é seu nome, jovem?", "Ótimo te conhecer, jovem {nome}!", "No início de tudo, as pessoas vieram se abrigar na igreja, e ficamos bem por um tempo graças aos recursos guardados.\nMas depois de um tempo, as pessoas enlouqueceram e fugiram...\nAgora, só resta eu.", null, "Sim! Uma das pessoas levou meu cachorro Billy e eu não tenho condições de ir procura-lo...\nMas sei que ele está na floresta.\nEncontre meu cachorro Billy e eu te darei uma comida enlatada como agradecimento!", "Muito obrigado, boa sorte, {nome}...", "O quê? Ah, certo, você está em seu direito de recusar... acho que nunca mais verei meu Billy...\n", "Ah, meu pequeno Billy! Tão bom ver você bem!! Muito obrigado, jovem {nome}. Aqui está meu agradecimento!", "Finalmente tenho meu Billy de novo...");

        // return new Npc("John", 100, 100, 0, 10, 0, "Você vê um homem baixinho, com cabelos ralos e um grande manto jogado sobre o corpo.\nHá cortes e ferimentos por seu rosto enrugado.\n\nVocê quer falar com ele?\n", MissoesDoJogo.CriaMissaoPadre(), dialogo);

        return CatalogoNpcs.Criar("padre");
    }
    public static Npc CriaCachorro()
    {
        // Dialogo dialogo = new Dialogo("Auauau!", "Auauau...?", null, "Auauauauau...", null, "Auau.", "Auuu!!", null, null, null);

        // return new Npc("Billy", 40, 40, 0, 10, 0, "Você vê um cachorrinho bulldog, com pelos brancos e curtos, mas meio manchados de sangue e sujeira.\nApesar disso, ele parece bem. Ao redor do pescoço, há uma coleira vermelha com o nome 'Billy' cravado no pingente de prata.\n", null, dialogo);

        return CatalogoNpcs.Criar("cachorro");
    }
    public static Npc CriaEnfermeira()
    {
        // Dialogo dialogo = new Dialogo("Oh, outro sobrevivente! Olá!", "Me chamo Grace e sou a única enfermeira desse hospital. Como você se chama?", "É tão bom ver alguém que não está morto, {nome}...", "Quando tudo aconteceu, o hospital estava um caos! Pacientes se transformando e atacando os médicos...\nFiz o que pude para cuidar dos doentes, mas não foi o suficiente... e agora me machuquei com um pedaço de ferro solto.", null, "Sim! Preciso dos remédios que estão no armário principal, mas não consigo encontrar as chaves, mas os corredores estão cheios de mortos-vivos...\nConsegue encontrar a chave e trazer os remédios para mim? Irei tratar de todas as suas feridas se conseguir fazer isso.", "Obrigada, {nome}! Tome cuidado.", "Oh? Certo... boa sorte em sua jornada.\n", "Você trouxe os remédios, obrigada, {nome}!\nAgora, mostre-me onde estão seus machucados para que eu possa te ajudar...", "Espero que esteja se sentindo melhor.");

        // return new Npc("Grace", 100, 100, 0, 10, 0, "Você vê uma mulher esguia, de cabelos loiros e curtos, emaranhados pelo sangue seco.\nSuas roupas parecem muito leves para protegê-la de zombies.\n\nVocê quer falar com ela?\n", MissoesDoJogo.CriaMissaoEnfermeira(), dialogo);

        return CatalogoNpcs.Criar("enfermeira");
    } 
    public static Npc CriaProfessora()
    {
        // Dialogo dialogo = new Dialogo("Ah, você também está vivo! Espere um momento!", "Por favor, me ajude! Sou a professora Sarah, qual é seu nome?", "Por favor, {nome}, preciso que você vá buscar uma das minhas alunas!", "Tudo aconteceu tão rápido... em um momento, estávamos tendo aula normalmente e no outro havia garras arranhando a porta da sala!\nE a partir daí, foi de mal para pior! Perdi todos os meus alunos...", null, "Sim! Minha única aluna restante se prendeu em uma sala de aula e eu não consigo chegar até ela para tira-la de lá!\nO nome dela é Mary, ela está com tanto medo... procure a pequena Mary e me diga se ela está bem.\nTenho um kit médico guardado, posso te entrega-lo como agradecimento.", "Sério? Muito obrigada, {nome}! Que a sorte te acompanhe!", "Oh? Como você pode negar? Ela é apenas uma criança!\nUgh, eu devia ter imaginado...!\n", "Ela está viva?! Graças a Deus... Assim que os corredores estiverem livres, eu mesma vou buscá-la. Muito obrigada, {nome}! Aqui está o kit médico que prometi, e boa sorte!", "É bom saber que ainda estamos vivos, apesar de tudo...");

        // return new Npc("Sarah", 100, 100, 0, 20, 0, "Você vê uma mulher alta, cabelos amarrados em um coque e uma feição séria.\nSua postura firme indica que ela ocupa -- ou ocupava -- uma posição de autoridade.\n\nVocê quer falar com ela?\n", MissoesDoJogo.CriaMissaoProfessora(), dialogo);

        return CatalogoNpcs.Criar("professora");
    }
    public static Npc CriaCrianca()
    {
        // Dialogo dialogo = new Dialogo("Ahh!! Não se aproxime!", "Ah! Você é uma pessoa normal igual a mim? Eu estou com tanto medo daqueles monstros... me chamo Mary!", "Ah, você veio me buscar? A tia Sarah deve estar me procurando... Eu estava tão assustada que me tranquei nessa sala!", "Todos os meus coleguinhas começaram a ficar agressivos e então eu soltei a mão da tia Sarah e sai correndo com medo... ", null, "Sim!! Você pode avisar a tia Sarah que estou bem? Vou ficar trancada aqui até ela vir me buscar, é mais seguro.", "Obrigada! Não vou abrir a porta pra ninguém, prometo!\n", "Ahh...?\n", null, null);

        // return new Npc("Mary", 60, 60, 0, 10, 0, "Você vê uma garotinha encolhida no canto da sala. Suas roupas estão manchadas e parcialmente rasgadas.\nEla está tremendo e chorando.\n\nVocê quer falar com ela?\n", null, dialogo);

        return CatalogoNpcs.Criar("crianca");
    }
}