using rpgMapa;
using rpgPortasDoJogo;
using rpgSala;
using rpgNpcsDoJogo;
using rpgItensDoJogo;
using rpgZombiesDoJogo;
using rpgPorta;
using rpgConteudo;

namespace rpgSalasDoJogo;

public class SalasDoJogo
{  
    public Random random {get; private set;}
    public Mapa Mapa {get; private set;}

    //delegacia
    private Sala recepcaoDelegacia = null!;
    private Sala vestiarioDelegacia = null!;
    private Sala salaDeArmas = null!;

    //biblioteca
    private Sala recepcaoBiblioteca = null!;
    private Sala salaEstudosBiblioteca = null!;
    private Sala salaDeArquivosBiblioteca = null!;

    //mercado
    private Sala corredoresMercado = null!;
    private Sala estoqueMercado = null!;
    private Sala escritorioGerenteMercado = null!;

    //escola
    private Sala patioEscola = null!;
    private Sala corredoresEscola = null!;
    private Sala refeitorioEscola = null!;
    private Sala enfermariaEscola = null!;
    private Sala salaDeAula = null!;

    //laboratório
    private Sala hallEntradaLaboratorio = null!;
    private Sala salaDeSegurancaLaboratorio = null!;
    private Sala areaExperimentosLaboratorio = null!;

    //casa abandonada
    private Sala salaCasa = null!;
    private Sala quartoCasa = null!;
    private Sala cozinhaCasa = null!;
    private Sala poraoCasa = null!;

    //igreja
    private Sala presbiterioIgreja = null!;
    private Sala sacristiaIgreja = null!;

    //posto de gasolina
    private Sala lojaConvenienciaPosto = null!;
    private Sala patioPosto = null!;
    private Sala garagemPosto = null!;

    //hospital
    private Sala recepcaoHospital = null!;
    private Sala utiHospital = null!;
    private Sala necroterioHospital = null!;
    private Sala estoqueHospital = null!;

    public SalasDoJogo(Mapa mapa, Random random){
        this.random = random;
        this.Mapa = mapa;

        CriaInstanciaSalas(mapa);
        AdicionarSalas(mapa);
        AdicionarNpcs();
        AdicionarItens();
        AdicionarZombies();
    }

    //salas trancadas
    private static Sala CriaSalaDeArmas(Mapa mapa)
    {
        return new Sala("Sala de armas", "Uma porta reforçada dá acesso a suportes de metal com escopetas, munições e coletes táticos. O arsenal que o policial Ethan precisava para resistir", mapa.delegacia, null);
    }
    private static Sala CriaSalaDeAula(Mapa mapa)
    {
        return new Sala("Sala de aula", "Carteiras empilhadas contra a porta e desenhos infantis na parede. No fundo do cômodo, a pequena Mary se esconde encolhida, assustada com o barulho dos infectados", mapa.escola, null);
    }
    private static Sala CriaSalaDeArquivosBiblioteca(Mapa mapa)
    {
        return new Sala("Sala de arquivos", "Prateleiras altas repletas de pastas confidenciais e documentos antigos. Em uma das mesas, há arquivos cruciais para as pesquisas do cientista Freddie", mapa.biblioteca, null);
    }
    private static Sala CriaEstoqueHospital(Mapa mapa)
    {
        return new Sala("Estoque do hospital", "Prateleiras organizadas e caixas lacradas contendo antissépticos, gazes, seringas e itens de cura essenciais para socorrer os feridos", mapa.hospital, null);
    }
    private static Sala CriaAreaExperimentosLaboratorio(Mapa mapa)
    {
        return new Sala("Sala do laboratório", "Tubos de ensaio quebrados, centrífugas ainda ligadas e equipamentos de ponta. E ao longe, uma figura assustadora...", mapa.laboratorio, null);
    }
    //salas comuns

    //delegacia
    private static Sala CriaRecepcaoDelegacia(Mapa mapa)
    {
        return new Sala("Recepção", "A recepção da delegacia. Está virada de cabeça para baixo, com papéis jogados e sangue espalhado pelo chão...", mapa.delegacia, null);
    }      
    private static Sala CriaVestiarioDelegacia(Mapa mapa)
    {
        return new Sala("Vestiário", "Armários de metal arrombados e fardamentos rasgados pelo chão. Um forte cheiro de suor e mofo impregna o ar", mapa.delegacia, null);
    } 

    //biblioteca
    private static Sala CriaRecepcaoBiblioteca(Mapa mapa)
    {
        return new Sala("Recepção", "Apesar do sangue manchando as paredes, a recepção antiquada ainda tem seu charme", mapa.biblioteca, null);
    } 
    private static Sala CriaSalaEstudosBiblioteca(Mapa mapa)
    {
        return new Sala("Sala de estudos", "Feita para estudantes aproveitarem melhor o silêncio da biblioteca", mapa.biblioteca, null);
    } 

    //mercado
    private static Sala CriaCorredoresMercado(Mapa mapa)
    {
        return new Sala("Corredores", "Prateleiras tombadas e embalagens rasgadas cobrem o chão. O cheiro de comida estragada é insuportável", mapa.mercado, null);
    }      
    private static Sala CriaEstoqueMercado(Mapa mapa)
    {
        return new Sala("Estoque", "Caixas de papelão rasgadas e pallets vazios. Quem passou por aqui levou quase tudo", mapa.mercado, null);
    }     
    private static Sala CriaEscritorioGerenteMercado(Mapa mapa)
    {
        return new Sala("Escritório do gerente", "Documentos espalhados sobre a mesa de madeira e monitores quebrados", mapa.mercado, null);
    }     

    //escola
    private static Sala CriaPatioEscola(Mapa mapa)
    {
        return new Sala("Pátio", "Mochilas infantis e brinquedos espalhados no gramado cinzento, manchado por poças de sangue seco", mapa.escola, null);
    }     
    private static Sala CriaCorredoresEscola(Mapa mapa)
    {
        return new Sala("Corredores", "Armários amassados e pichações de socorro nas paredes", mapa.escola, null);
    }     
    private static Sala CriaRefeitorioEscola(Mapa mapa)
    {
        return new Sala("Refeitório", "Mesas compridas viradas como barricadas improvisadas", mapa.escola, null);
    }     
    private static Sala CriaEnfermariaEscola(Mapa mapa)
    {
        return new Sala("Enfermaria", "Macas dobráveis com lençóis manchados e frascos de antisséptico vazios espalhados pelo piso de linóleo", mapa.escola, null);
    }     

    //laboratorio
    private static Sala CriaHallEntradaLaboratorio(Mapa mapa)
    {
        return new Sala("Hall de entrada", "Luzes de emergência piscando em vermelho. O vidro da catraca de acesso está completamente estilhaçado", mapa.laboratorio, null);
    }     
    private static Sala CriaSalaDeSegurancaLaboratorio(Mapa mapa)
    {
        return new Sala("Sala de segurança", "Múltiplos monitores exibindo estática e botões de alarme piscando", mapa.laboratorio, null);
    }      

    //casa abandonada
    private static Sala CriaSalaCasa(Mapa mapa)
    {
        return new Sala("Sala", "Móveis cobertos por lençóis encardidos e uma camada espessa de poeira. Fotos de família continuam na parede", mapa.casaAbandonada, null);
    }     
    private static Sala CriaQuartoCasa(Mapa mapa)
    {
        return new Sala("Quarto", "A cama está desarrumada e as gavetas das cômodas foram arrancadas e viradas no chão", mapa.casaAbandonada, null);
    }     
    private static Sala CriaCozinhaCasa(Mapa mapa)
    {
        return new Sala("Cozinha", "Pratos quebrados na pia e moscas sobre os restos da última refeição que nunca foi terminada", mapa.casaAbandonada, null);
    }     
    private static Sala CriaPoraoCasa(Mapa mapa)
    {
        return new Sala("Porão", "Um cômodo escuro e úmido, abarrotado de caixas velhas. A luz que vem da escada mal consegue iluminar os cantos", mapa.casaAbandonada, null);
    }     

    //igreja
    private static Sala CriaPresbiterioIgreja(Mapa mapa)
    {
        return new Sala("Presbitério", "Bancos de madeira alinhados em direção ao altar, com velas queimadas até o fim e bíblias rasgadas", mapa.igreja, null);
    }     
    private static Sala CriaSacristiaIgreja(Mapa mapa)
    {
        return new Sala("Sacristia", "Armários de madeira nobre abertos, com túnicas sagradas jogadas no chão e cálices de metal amassados", mapa.igreja, null);
    }      

    //posto de gasolina
    private static Sala CriaLojaConvenienciaPosto(Mapa mapa)
    {
        return new Sala("Loja de conveniência", "Geladeiras abertas e prateleiras vazias. O balcão do caixa está manchado de sangue", mapa.postoDeGasolina, null);
    }     
    private static Sala CriaPatioPosto(Mapa mapa)
    {
        return new Sala("Pátio", "Bombas de combustível desligadas e veículos abandonados com as portas abertas", mapa.postoDeGasolina, null);
    }     
    private static Sala CriaGaragemPosto(Mapa mapa)
    {
        return new Sala("Garagem", "Carros erguidos nos elevadores hidráulicos e ferramentas espalhadas pela bancada. Manchas recentes de óleo cobrem o chão", mapa.postoDeGasolina, null);
    }     

    //hospital
    private static Sala CriaRecepcaoHospital(Mapa mapa)
    {
        return new Sala("Recepção", "Cadeiras de rodas abandonadas e fichas médicas espalhadas. A fita de isolamento ainda cerca o balcão", mapa.hospital, null);
    }     
    private static Sala CriaUTIHospital(Mapa mapa)
    {
        return new Sala("UTI", "Monitores desligados e macas cobertas de sangue seco. O cheiro de produtos químicos ainda é forte", mapa.hospital, null);
    }     
    private static Sala CriaNecroterioHospital(Mapa mapa)
    {
        return new Sala("Necrotério", "Gavetas de aço inoxidável abertas e fétidas. A temperatura ambiente subiu bastante desde que a energia caiu", mapa.hospital, null);
    }      

    private bool Chance(int porcentagem)
    {
        return random.Next(100) < porcentagem;
    }
    private void CriaInstanciaSalas(Mapa mapa)
    {
        salaDeArmas = CriaSalaDeArmas(mapa);

        Porta portaSalaDeArmas = PortasDoJogo.CriaPortaSalaDeArmas(salaDeArmas);

        salaDeArmas.AdicionarPorta(portaSalaDeArmas);

        ///////////////////////

        salaDeAula = CriaSalaDeAula(mapa);

        Porta portaSalaDeAula = PortasDoJogo.CriaPortaSalaDeAula(salaDeAula);

        salaDeAula.AdicionarPorta(portaSalaDeAula);

        ///////////////////////

        salaDeArquivosBiblioteca = CriaSalaDeArquivosBiblioteca(mapa);

        Porta portaSalaDeArquivosBiblioteca = PortasDoJogo.CriaPortaSalaArquivos(salaDeArquivosBiblioteca);

        salaDeArquivosBiblioteca.AdicionarPorta(portaSalaDeArquivosBiblioteca);

        ///////////////////////
        
        estoqueHospital = CriaEstoqueHospital(mapa);

        Porta portaEstoqueHospital = PortasDoJogo.CriaPortaEstoqueHospital(estoqueHospital);

        estoqueHospital.AdicionarPorta(portaEstoqueHospital);

        ///////////////////////
        
        areaExperimentosLaboratorio = CriaAreaExperimentosLaboratorio(mapa);

        Porta portaAreaExperimentosLaboratorio = PortasDoJogo.CriaPortaAreaExperimentos(areaExperimentosLaboratorio);

        areaExperimentosLaboratorio.AdicionarPorta(portaAreaExperimentosLaboratorio);

        ///////////////////////

        recepcaoDelegacia = CriaRecepcaoDelegacia(mapa);
        vestiarioDelegacia = CriaVestiarioDelegacia(mapa);

        recepcaoBiblioteca = CriaRecepcaoBiblioteca(mapa);
        salaEstudosBiblioteca = CriaSalaEstudosBiblioteca(mapa);

        corredoresMercado = CriaCorredoresMercado(mapa);
        estoqueMercado = CriaEstoqueMercado(mapa);
        escritorioGerenteMercado = CriaEscritorioGerenteMercado(mapa);

        patioEscola = CriaPatioEscola(mapa);
        corredoresEscola = CriaCorredoresEscola(mapa);
        refeitorioEscola = CriaRefeitorioEscola(mapa);
        enfermariaEscola = CriaEnfermariaEscola(mapa);

        hallEntradaLaboratorio = CriaHallEntradaLaboratorio(mapa);
        salaDeSegurancaLaboratorio = CriaSalaDeSegurancaLaboratorio(mapa);

        salaCasa = CriaSalaCasa(mapa);
        quartoCasa = CriaQuartoCasa(mapa);
        cozinhaCasa = CriaCozinhaCasa(mapa);
        poraoCasa = CriaPoraoCasa(mapa);

        presbiterioIgreja = CriaPresbiterioIgreja(mapa);
        sacristiaIgreja = CriaSacristiaIgreja(mapa);

        lojaConvenienciaPosto = CriaLojaConvenienciaPosto(mapa);
        patioPosto = CriaPatioPosto(mapa);
        garagemPosto = CriaGaragemPosto(mapa);

        recepcaoHospital = CriaRecepcaoHospital(mapa);
        utiHospital = CriaUTIHospital(mapa);
        necroterioHospital = CriaNecroterioHospital(mapa);
    }

    //add salas
    private void AdicionarSalas(Mapa mapa)
    {
        //delegacia
        mapa.delegacia.AdicionarSala(recepcaoDelegacia);
        mapa.delegacia.AdicionarSala(vestiarioDelegacia);
        mapa.delegacia.AdicionarSala(salaDeArmas);

        //biblioteca
        mapa.biblioteca.AdicionarSala(recepcaoBiblioteca);
        mapa.biblioteca.AdicionarSala(salaEstudosBiblioteca);
        mapa.biblioteca.AdicionarSala(salaDeArquivosBiblioteca);

        //mercado
        mapa.mercado.AdicionarSala(corredoresMercado);
        mapa.mercado.AdicionarSala(estoqueMercado);  
        mapa.mercado.AdicionarSala(escritorioGerenteMercado);

        //escola
        mapa.escola.AdicionarSala(patioEscola);
        mapa.escola.AdicionarSala(corredoresEscola);
        mapa.escola.AdicionarSala(refeitorioEscola);
        mapa.escola.AdicionarSala(enfermariaEscola);
        mapa.escola.AdicionarSala(salaDeAula);        

        //laboratorio
        mapa.laboratorio.AdicionarSala(hallEntradaLaboratorio);
        mapa.laboratorio.AdicionarSala(salaDeSegurancaLaboratorio);
        mapa.laboratorio.AdicionarSala(areaExperimentosLaboratorio);

        //casa abandonada
        mapa.casaAbandonada.AdicionarSala(salaCasa);
        mapa.casaAbandonada.AdicionarSala(quartoCasa);
        mapa.casaAbandonada.AdicionarSala(cozinhaCasa);
        mapa.casaAbandonada.AdicionarSala(poraoCasa);

        //igreja
        mapa.igreja.AdicionarSala(presbiterioIgreja);
        mapa.igreja.AdicionarSala(sacristiaIgreja);

        //posto de gasolina
        mapa.postoDeGasolina.AdicionarSala(lojaConvenienciaPosto);
        mapa.postoDeGasolina.AdicionarSala(patioPosto);
        mapa.postoDeGasolina.AdicionarSala(garagemPosto);

        //hospital
        mapa.hospital.AdicionarSala(recepcaoHospital);
        mapa.hospital.AdicionarSala(utiHospital);
        mapa.hospital.AdicionarSala(necroterioHospital);
        mapa.hospital.AdicionarSala(estoqueHospital);
    }

    //add itens, npcs e zombies
    private void AdicionarNpcs()
    {
        presbiterioIgreja.AdicionarNpc(NpcsDoJogo.CriaPadre());

        recepcaoDelegacia.AdicionarNpc(NpcsDoJogo.CriaPolicial());

        corredoresEscola.AdicionarNpc(NpcsDoJogo.CriaProfessora());

        salaDeAula.AdicionarNpc(NpcsDoJogo.CriaCrianca());

        utiHospital.AdicionarNpc(NpcsDoJogo.CriaEnfermeira()); 

        salaDeSegurancaLaboratorio.AdicionarNpc(NpcsDoJogo.CriaCientista());
    }
    private void AdicionarItens()
    {
        //delegacia
        recepcaoDelegacia.AdicionarItens(ItensDoJogo.CriaPistola());
        recepcaoDelegacia.AdicionarItens(ItensDoJogo.CriaMunicaoPistola());
        salaDeArmas.AdicionarItens(ItensDoJogo.CriaColete());
        salaDeArmas.AdicionarItens(ItensDoJogo.CriaMunicaoShotgun());

        if (Chance(40))
        {
            vestiarioDelegacia.AdicionarItens(ItensDoJogo.CriaBandagem());
        }      

        //biblioteca
        salaEstudosBiblioteca.AdicionarItens(ItensDoJogo.CriaChaveSalaBiblioteca());
        // salaDeArquivosBiblioteca.AdicionarItens(ItensDoJogo.CriaDiario());

        if(Chance(30))
        {
            salaEstudosBiblioteca.AdicionarItens(ItensDoJogo.CriaAgua());
        }
        if(Chance(30))
        {
            recepcaoBiblioteca.AdicionarItens(ItensDoJogo.CriaBandagem());
        }     

        //mercado
        corredoresMercado.AdicionarItens(ItensDoJogo.CriaComidaEnlatada());
        estoqueMercado.AdicionarItens(ItensDoJogo.CriaAgua());

        if (Chance(65))
        {
            estoqueMercado.AdicionarItens(ItensDoJogo.CriaComidaEnlatada());
        }
        if (Chance(40))
        {
            estoqueMercado.AdicionarItens(ItensDoJogo.CriaKitMed());
        }
        if (Chance(45))
        {
            corredoresMercado.AdicionarItens(ItensDoJogo.CriaBandagem());
        }
        if (Chance(50))
        {
            escritorioGerenteMercado.AdicionarItens(ItensDoJogo.CriaMunicaoPistola());
        }
        if (Chance(35))
        {
            escritorioGerenteMercado.AdicionarItens(ItensDoJogo.CriaSpray());
        }
        if (Chance(35))
        {
            escritorioGerenteMercado.AdicionarItens(ItensDoJogo.CriaMunicaoShotgun());
        }      

        //escola
        enfermariaEscola.AdicionarItens(ItensDoJogo.CriaChaveSalaDeAula());
        enfermariaEscola.AdicionarItens(ItensDoJogo.CriaBandagem());
        corredoresEscola.AdicionarItens(ItensDoJogo.CriaComidaEnlatada());

        if (Chance(35))
        {
            enfermariaEscola.AdicionarItens(ItensDoJogo.CriaAgua());
        }
        if (Chance(35))
        {
            corredoresEscola.AdicionarItens(ItensDoJogo.CriaMunicaoPistola());
        }
        if (Chance(25))
        {
            patioEscola.AdicionarItens(ItensDoJogo.CriaAgua());
        }

        //laboratorio
        salaDeSegurancaLaboratorio.AdicionarItens(ItensDoJogo.CriaChaveAreaExperimentos());
        hallEntradaLaboratorio.AdicionarItens(ItensDoJogo.CriaSpray());

        if (Chance(35))
        {
            hallEntradaLaboratorio.AdicionarItens(ItensDoJogo.CriaKitMed());
        }
        if (Chance(35))
        {
            salaDeSegurancaLaboratorio.AdicionarItens(ItensDoJogo.CriaKitMed());
        }
        if (Chance(35))
        {
            salaDeSegurancaLaboratorio.AdicionarItens(ItensDoJogo.CriaMunicaoShotgun());
        }     

        //casa abandonada
        salaCasa.AdicionarItens(ItensDoJogo.CriaAgua());
        quartoCasa.AdicionarItens(ItensDoJogo.CriaMochila());

        if (Chance(60))
        {
            cozinhaCasa.AdicionarItens(ItensDoJogo.CriaComidaEnlatada());
        }
        if (Chance(50))
        {
            cozinhaCasa.AdicionarItens(ItensDoJogo.CriaBandagem());
        }
        if (Chance(35))
        {
            quartoCasa.AdicionarItens(ItensDoJogo.CriaSpray());
        }
        if (Chance(50))
        {
            poraoCasa.AdicionarItens(ItensDoJogo.CriaMunicaoPistola());
        }
        if (Chance(35))
        {
            poraoCasa.AdicionarItens(ItensDoJogo.CriaMunicaoShotgun());
        }   

        //igreja
        presbiterioIgreja.AdicionarItens(ItensDoJogo.CriaComidaEnlatada());
        
        if (Chance(50))
        {
            sacristiaIgreja.AdicionarItens(ItensDoJogo.CriaBandagem());
        }
        if (Chance(40))
        {
            sacristiaIgreja.AdicionarItens(ItensDoJogo.CriaAgua());
        }
        if (Chance(15))
        {
            sacristiaIgreja.AdicionarItens(ItensDoJogo.CriaKitMed());
        }
        if (Chance(50))
        {
            presbiterioIgreja.AdicionarItens(ItensDoJogo.CriaMunicaoPistola());
        }  

        //posto de gasolina
        lojaConvenienciaPosto.AdicionarItens(ItensDoJogo.CriaAgua());
        lojaConvenienciaPosto.AdicionarItens(ItensDoJogo.CriaChaveSalaDeArmas());
        patioPosto.AdicionarItens(ItensDoJogo.CriaMapaDaCidade());
        garagemPosto.AdicionarItens(ItensDoJogo.CriaPeDeCabra());
        
        if (Chance(70))
        {
            lojaConvenienciaPosto.AdicionarItens(ItensDoJogo.CriaComidaEnlatada());
        }
        if (Chance(45))
        {
            lojaConvenienciaPosto.AdicionarItens(ItensDoJogo.CriaBandagem());
        }
        if (Chance(30))
        {
            patioPosto.AdicionarItens(ItensDoJogo.CriaSpray());
        }
        if (Chance(50))
        {
            garagemPosto.AdicionarItens(ItensDoJogo.CriaMunicaoPistola());
        }        

        //hospital
        recepcaoHospital.AdicionarItens(ItensDoJogo.CriaChaveEstoqueHospital());
        estoqueHospital.AdicionarItens(ItensDoJogo.CriaCaixaBandagens());
        utiHospital.AdicionarItens(ItensDoJogo.CriaBandagem());

        if (Chance(65))
        {
            utiHospital.AdicionarItens(ItensDoJogo.CriaSpray());
        }
        if (Chance(45))
        {
            necroterioHospital.AdicionarItens(ItensDoJogo.CriaSpray());
        }
        if (Chance(40))
        {
            utiHospital.AdicionarItens(ItensDoJogo.CriaAgua());
        }
        if (Chance(35))
        {
            utiHospital.AdicionarItens(ItensDoJogo.CriaMunicaoShotgun());
        }
        if (Chance(40))
        {
            recepcaoHospital.AdicionarItens(ItensDoJogo.CriaMunicaoPistola());
        } 
    }
    public void LiberarDiarioMissaoCientista()
    {
        if (!salaDeArquivosBiblioteca.Itens.Any(i => i.tipoItem == rpgTipoItem.TipoItem.Diario))
        {
            salaDeArquivosBiblioteca.AdicionarItens(ItensDoJogo.CriaDiario());
        }
    }
    private void AdicionarZombies()
    {
        //delegacia
        recepcaoDelegacia.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        vestiarioDelegacia.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());

        if(Chance(50))
        {
            vestiarioDelegacia.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        }

        //igreja
        sacristiaIgreja.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());

        if(Chance(50))
        {
            presbiterioIgreja.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        }
        if(Chance(10))
        {
            sacristiaIgreja.AdicionarZombie(ZombiesDoJogo.CriaZombieJumper());
        }        

        //posto de gasolina
        patioPosto.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        lojaConvenienciaPosto.AdicionarZombie(ZombiesDoJogo.CriaZombieJumper());        
        garagemPosto.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());

        if(Chance(50))
        {
            garagemPosto.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        }        

        //mercado
        corredoresMercado.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        corredoresMercado.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        corredoresMercado.AdicionarZombie(ZombiesDoJogo.CriaZombieJumper());

        if(Chance(40))
        {
            corredoresMercado.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        }
        if(Chance(5))
        {
            escritorioGerenteMercado.AdicionarZombie(ZombiesDoJogo.CriaZombieTank());
        }        

        //casa abandonada
        poraoCasa.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());

        if(Chance(40))
        {
            quartoCasa.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        }        
        if(Chance(40))
        {
            cozinhaCasa.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        }         

        //escola
        refeitorioEscola.AdicionarZombie(ZombiesDoJogo.CriaZombieTank());
        enfermariaEscola.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        patioEscola.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());

        if(Chance(20))
        {
            patioEscola.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        }        

        //biblioteca
        recepcaoBiblioteca.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());        

        //hospital
        recepcaoHospital.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        utiHospital.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        necroterioHospital.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        necroterioHospital.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());

        if(Chance(40))
        {
            utiHospital.AdicionarZombie(ZombiesDoJogo.CriaZombieJumper());
        }
        if(Chance(60))
        {
            necroterioHospital.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        }        

        //laboratorio
        salaDeSegurancaLaboratorio.AdicionarZombie(ZombiesDoJogo.CriaZombieComumForte());
        salaDeSegurancaLaboratorio.AdicionarZombie(ZombiesDoJogo.CriaZombieJumper());
        hallEntradaLaboratorio.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        hallEntradaLaboratorio.AdicionarZombie(ZombiesDoJogo.CriaZombieComumFraco());
        areaExperimentosLaboratorio.AdicionarZombie(ZombiesDoJogo.CriaZombieFinal());
    }                                                                                
}