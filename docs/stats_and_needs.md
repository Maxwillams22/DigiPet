# Stats e Necessidades - Estado Atual

Este documento registra os dados de gameplay que o projeto realmente usa hoje e como eles se conectam aos sistemas de necessidade.

Ele tambem deixa claro o que ainda nao existe como sistema formal, para evitar assumir uma arquitetura de stats que o codigo atual ainda nao possui.

## Visao Geral

Hoje o projeto ainda nao possui um sistema centralizado de stats como `fome`, `humor`, `energia`, `banheiro` e `saude` com estrutura propria.

O que existe na pratica e uma combinacao de:

- `PlayerPrefs` para persistencia simples;
- contadores temporarios em memoria;
- coroutines de UI;
- triggers de animacao;
- fluxo manual entre scripts.

## Dados Persistidos Hoje

Atualmente o projeto salva localmente no aparelho usando `PlayerPrefs`.

Chaves identificadas:

- `faseAtual`
- `comida`

## `faseAtual`

Responsavel por:

- definir em qual fase do Digimon o jogo deve iniciar;
- controlar qual prefab sera instanciado em `DigiPet.InicializarFase()`.

Uso atual:

- lido no `Start` de `DigiPet`;
- salvo ao evoluir;
- salvo ao regredir;
- salvo ao finalizar nascimento/transicoes.

Valor atual esperado:

- inteiro representando o indice em `Digievolucoes.fases[]`.

## `comida`

Responsavel por:

- acumular o progresso de alimentacao do pet.

Fluxo atual:

- toda chamada de `DigiPet.comer()` soma `10`;
- ao atingir `100` ou mais, o valor volta para `0`;
- ao resetar, o `ChatBubble` mostra necessidade de banheiro.

Interpretacao atual:

- `comida` funciona como um acumulador de alimentacao, nao como um sistema formal de fome;
- ele serve mais como gatilho de gameplay do que como stat continuo do pet.

## Dados Temporarios em Memoria

### `estaComendo`

Local:

- `DigiPet`

Funcao:

- impedir que o jogador dispare `comer()` varias vezes simultaneamente.

Tipo:

- estado momentaneo de interacao

Persistencia:

- nao persistido

### `carinhoAtual`

Local:

- `CarinhoDetector`

Funcao:

- contar quantos movimentos validos de carinho foram detectados.

Uso atual:

- aciona chacoalhos do ovo em marcos especificos;
- ao atingir `carinhoMaximo`, chama `digiPet.Digievoluir()`.

Persistencia:

- nao persistido

Observacao importante:

- esse contador e relevante apenas para a fase inicial de carinho no ovo;
- ele e resetado ao reiniciar a cena ou o objeto.

### `tocandoTela`, `esperandoParaMostrarMao`, `tempoPressionado`

Local:

- `CarinhoDetector`

Funcao:

- controlar o gesto e a exibicao visual da mao durante o carinho.

Persistencia:

- nao persistidos

## Necessidades Visiveis Hoje

O projeto ja possui UI para necessidades por meio de `ChatBubble`, mas ainda nao tem um gerenciador central de necessidades.

Necessidades implementadas na UI:

- fome
- banheiro

Sprites atuais no `ChatBubble`:

- `iconeFome`
- `iconeBanheiro`

## Como o `ChatBubble` Funciona Hoje

`ChatBubble` nao calcula necessidade. Ele apenas exibe o icone que outro sistema mandar mostrar.

Metodos publicos relevantes:

- `MostrarFome()`
- `MostrarBanheiro()`
- `Parar()`
- `DefinirAlvo(Transform novoAlvo)`

Fluxo atual de exibicao:

- seta o sprite;
- mostra por `3s`;
- esconde;
- espera `1s`;
- repete indefinidamente ate `Parar()`.

Observacao importante:

- a documentacao conceitual falava em reaparecer a cada `10s`, mas o codigo atual repete a cada `4s` no total (`3s` visivel + `1s` oculto).

## Gatilhos de Necessidade Identificados

### Banheiro

Gatilho atual:

- `comida >= 100` em `DigiPet.comer()`

Acao:

- `chatBubbleUI.MostrarBanheiro()`

Resolucao atual:

- `PainelBanheiroControlador.RotinaUsarBanheiro()` chama `chatBubbleUI.Parar()`

Conclusao:

- o ciclo de banheiro ja existe de forma funcional, mas ainda sem stat formal de banheiro.

### Fome

O `ChatBubble` tem suporte visual para fome, mas nao foi encontrado um fluxo ativo no codigo atual que chame `MostrarFome()`.

Conclusao:

- a necessidade de fome existe como UI preparada, mas ainda nao esta conectada a um sistema de gameplay real.

## Sono

O sono ja existe como fluxo de interacao e animacao, mas ainda nao aparece como stat persistente.

Sistema envolvido:

- `PainelBanheiroControlador`

Comportamento atual:

- toca animacao `sleep`;
- instancia `SleepAura`;
- fecha os olhos via `PiscarOlhos.FecharOlhos()`;
- reduz a luz principal;
- toca audio em loop;
- ao acordar, reabre os olhos, toca `awake` e interrompe o audio.

Conclusao:

- sono hoje e um fluxo de estado visual/interativo, nao um atributo numerico persistido.

## Afeto / Carinho

O afeto atual tambem nao existe como stat formal.

O que existe:

- `CarinhoDetector` detecta gestos validos no ovo;
- usa `carinhoAtual` como contador;
- com marcos definidos em `carinhosParaChacoalhar`;
- ao atingir `carinhoMaximo`, dispara `Digievoluir()`.

Conclusao:

- carinho hoje funciona como gatilho de evolucao inicial, nao como um sistema continuo de afeto do pet.

## O que Ainda Nao Existe como Sistema Formal

Nao foi encontrado no codigo atual um sistema central de:

- fome continua
- banheiro continuo
- energia
- humor
- saude
- status negativos
- prioridades de necessidade
- degradacao passiva de stats ao longo do tempo

## Modelo Conceitual Atual

Hoje o jogo opera mais ou menos assim:

- `faseAtual` define a forma atual;
- `comida` acumula progresso de alimentacao;
- alimentacao excessiva gera necessidade de banheiro;
- carinho no ovo gera progresso para evolucao inicial;
- sono e banheiro sao fluxos acionados por UI;
- `ChatBubble` apenas reflete sinais enviados por outros scripts.

## Implicacoes Para Proximos Sistemas

Antes de implementar evolucao condicional, humor, save completo e status centralizado, sera importante decidir:

- se os stats vao viver em uma classe de runtime dedicada;
- quais stats serao persistidos;
- como cada necessidade cresce e diminui com o tempo;
- se `ChatBubble` vai continuar passivo ou passar a ouvir um gerenciador de necessidades;
- se `PlayerPrefs` continuara sendo usado diretamente ou apenas atraves de um `SaveSystem`.

## Recomendacao de Evolucao

O passo natural sem quebrar o projeto atual seria criar algo como:

- `PetRuntimeStats`
- `PetSaveData`
- `NeedType`
- `NeedController`

Mantendo `DigiPet` como orquestrador, mas removendo a responsabilidade de gerenciar stats diretamente por `PlayerPrefs`.
