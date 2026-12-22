# 🧟 Dead.ToString()

**Um RPG de texto de sobrevivência em um apocalipse zombie, feito em C# e jogado direto no terminal.**

Explore uma cidade tomada por mortos-vivos, ajude sobreviventes, lute com o que tiver à mão e descubra o que causou tudo isso.
O projeto foi criado para **praticar Programação Orientada a Objetos e C#** do zero, sem engines, bibliotecas ou APIs externas.

---

## 🎮 Como jogar

1. Escolha um nome para o seu personagem.
2. No menu principal, use os **números** para escolher uma ação (`[1] Explorar`, `[3] Abrir inventário`...).
3. Para se mover entre locais, use as direções: **N**orte, **L**este, **O**este, **S**ul e **V** para voltar.
4. Dentro de locais com salas, explore cada sala procurando itens, zombies e sobreviventes.
5. Combate é por turnos: ataque, mire para preparar um disparo, defenda-se dos ataques inimigos, recarregue, use itens do inventário ou tente fugir.

> 💡 Recursos são escassos. Nem toda luta vale a pena, e algumas portas só abrem com a chave certa.

**Duração estimada:** cerca de 30 a 40 minutos indo direto ao objetivo e de 1h a 1h30 explorando tudo e fazendo todas as missões.

---

## ✨ Funcionalidades

- **Mapa com 11 locais e 30 salas**, com portas trancadas, chaves e um mapa que revela os destinos.
- **Combate por turnos** com cálculo de dano, defesa parcial, mira, fuga baseada em agilidade, emboscadas e loot deixado pelos zombies.
- **Inimigos com diferentes comportamentos**, incluindo ataques pesados, ataques duplos e preparação de golpes.
- **Chefe final com duas fases**, que altera seu comportamento durante o combate.
- **5 tipos de zombies**, cada um com atributos, descrições e comportamentos próprios.
- **Inventário com capacidade limitada**, armas com munição e recarga, consumíveis, equipamentos (mochila e colete) e itens de missão.
- **6 sobreviventes humanos** com diálogos ramificados e **5 missões** com recompensas.
- **Diário lido dentro do jogo**, que revela parte da história.
- **2 finais principais (bom e ruim)** e um encerramento indefinido caso o jogador decida abandonar a partida pelo menu principal.
- **Tela de status final**, com informações sobre a jornada, vida restante, missões concluídas e resultado da partida.

---

## 🧱 Arquitetura

```
Enums/               Tipos usados pelo jogo (itens, armas, munições, zombies, chaves)
Itens/               Item, Arma, Consumivel, Chave, Municao e Inventario
Seres/               SerVivo, Pessoa, Jogador, Npc e Zombie
Local/               Mapa, Local, Sala e Porta
Jogo/                Jogo (loop principal), Combate, Missao e Dialogo
Jogo/Sistemas/       Exploracao, Navegacao, InteracaoInventario, GerenciadorMissoes
Jogo/Interface/      Menus e exibição de status no console
Jogo/Dados/          Criação do conteúdo do jogo (itens, zombies, NPCs, salas, missões)
Jogo/Validacao/      Validação das entradas do jogador
```

### Hierarquia de classes

```mermaid
classDiagram
    SerVivo <|-- Pessoa
    SerVivo <|-- Zombie
    Pessoa <|-- Jogador
    Pessoa <|-- Npc
    Item <|-- Arma
    Item <|-- Chave
    Item <|-- Consumivel
    Item <|-- Municao
    Jogador *-- Inventario
    Inventario o-- Item
    Mapa *-- Local
    Local *-- Sala
    Sala o-- Zombie
    Sala o-- Npc
    Sala o-- Item
    Npc o-- Missao
    Npc o-- Dialogo
```

---

## 📚 Conceitos aplicados

| Conceito | Onde aparece |
|---|---|
| **Herança** | `SerVivo → Pessoa → Jogador/Npc`, `SerVivo → Zombie`, `Item → Arma/Chave/Consumivel/Municao` |
| **Encapsulamento** | Propriedades com `private set`/`protected set`; o estado muda só por métodos (`Inventario.GuardarItem`, `SerVivo.TomarDano`...) |
| **Composição** | `Jogador` tem um `Inventario`; `Local` tem `Sala`s; `Npc` tem `Missao` e `Dialogo` |
| **Enums** | Tipos de item, arma, munição, chave, zombie e opções de menu |
| **Coleções e LINQ** | `List<T>`, `IReadOnlyList<T>`, `OfType<T>()`, `Where`, `Any`, `Select` |
| **Recursos modernos do C#** | Nullable reference types, `switch` expressions, pattern matching (`is Municao m`), collection expressions |
| **Separação de responsabilidades** | Sistemas (exploração, navegação, missões), interface e dados em pastas distintas |

---

## 🎮 Próximos passos para o desenvolvimento

- Introduzir interface e/ou polimorfismo.
- Carregar o conteúdo (salas, itens, NPCs) de arquivos JSON em vez de código.
- Expandir a história do universo onde o jogo se passa.

---

## ▶️ Como executar

**Requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) em Windows, Linux ou macOS.

```bash
git clone https://github.com/maria-isabella410/Dead.ToString_WIP.git
cd Dead.ToString_WIP
dotnet run
```

O .NET restaura tudo automaticamente. Não há dependências externas.

---

## 👤 Desenvolvimento

Desenvolvido por **Maria Isabella** como projeto de estudo de C# e POO.
