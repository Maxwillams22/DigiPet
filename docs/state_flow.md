# Fluxo de Estado do Pet - Implementacao Atual

Este documento descreve os estados e transicoes que o projeto possui hoje, mesmo sem uma FSM formal.

O codigo atual ja apresenta estados reais, mas eles estao distribuidos entre `DigiPet`, coroutines, UI, camera, prefabs de transicao e scripts auxiliares.

## Visao Geral

Hoje o pet nao usa uma `Finite State Machine` explicita, mas o jogo ja opera com estados implicitos como:

- fase inicial / ovo;
- nascimento;
- gameplay ativo;
- comendo;
- evoluindo;
- usando banheiro;
- dormindo;
- acordando.

Esses estados ainda nao sao representados por enum unica nem por uma camada central de transicoes.

## Estado Estrutural Principal: Fase de Evolucao

O eixo principal do estado do pet hoje e `faseAtual`.

Fonte:

- `PlayerPrefs`
- `DigiPet.faseAtual`
- `Digievolucoes.fases[]`

Regras:

- `faseAtual = 0` representa o estado inicial antes do nascimento completo;
- `faseAtual = 1` e o primeiro Digimon nascido;
- `faseAtual = 2` e a fase seguinte obtida por transicao bebe;
- fases posteriores usam troca direta de prefab com video opcional.

## Fluxo 1 - Inicializacao

Ao abrir a cena:

1. `DigiPet.Start()` le `faseAtual` de `PlayerPrefs`;
2. esconde a UI de video;
3. desativa `ilha`;
4. desativa `principio`;
5. chama `ExibirBotoes(faseSalva)`;
6. chama `InicializarFase(faseSalva)`.

Em `InicializarFase(fase)`:

1. alterna `ilha` e `principio`;
2. destrói `modeloAtual` anterior;
3. instancia `digimonAtual.fases[fase]`;
4. ajusta alvo da `ChatBubble`;
5. garante a existencia de `FocoCamera`.

Resultado:

- o pet entra no estado de gameplay correspondente a fase carregada.

## Fluxo 2 - Carinho no Ovo

Script principal:

- `CarinhoDetector`

Estados implicitos envolvidos:

- aguardando toque;
- toque pressionado;
- exibindo mao;
- detectando movimento valido;
- chacoalhando ovo;
- pronto para evoluir.

Fluxo:

1. jogador toca fora da UI;
2. sistema espera `tempoParaMostrarMao`;
3. a mao aparece;
4. raycast verifica se o gesto esta sobre o modelo atual;
5. se a distancia do movimento superar `distanciaMinima`, incrementa `carinhoAtual`;
6. em marcos de `carinhosParaChacoalhar`, aciona `OvoChacoalhante2.ComecarChacoalhar()` e som;
7. ao atingir `carinhoMaximo`, chama `digiPet.Digievoluir()`.

Resultado:

- o carinho funciona como estado de progressao para eclodir/evoluir o ovo.

## Fluxo 3 - Nascimento

Disparado por:

- `DigiPet.Digievoluir()` quando `proximaFase == 1`

Sequencia:

1. `chatBubbleUI.Parar()`;
2. `IniciarNascimento()`;
3. `modeloAtual` e desativado;
4. instancia `sequenciaNascimentoPrefab`;
5. o prefab `SequenciaNascimento` executa a animacao completa;
6. ao longo da sequencia, o ovo aparece, chacoalha, racha, explode e instancia o bichinho;
7. ao final, a sequencia se remove;
8. `DigiPet` persiste a fase.

Estado implicito:

- durante a sequencia, o pet nao esta em gameplay normal;
- a transicao inteira e controlada pelo prefab da sequencia.

## Fluxo 4 - Digievolucao Bebe

Disparado por:

- `DigiPet.Digievoluir()` quando `proximaFase == 2`

Sequencia:

1. `chatBubbleUI.Parar()`;
2. `IniciarDigievolucaoBebe()`;
3. `modeloAtual` e desativado;
4. instancia `TransicaoDigievolucaoBebePrefab`;
5. a camera recebe zoom permanente;
6. o modelo antigo e reencenado no prefab da transicao;
7. particulas e audio sao disparados;
8. o modelo novo e instanciado;
9. a transicao encerra;
10. `digiPet.FinalizarNascimento()` e chamado.

Observacao:

- apesar do nome, `FinalizarNascimento()` fecha tambem esse fluxo de digievolucao.

## Fluxo 5 - Digievolucoes Posteriores

Disparado por:

- `DigiPet.Digievoluir()` quando `proximaFase > 2`

Sequencia:

1. tenta buscar `VideoClip` em `VideosDigievolucoes.GetVideoParaFase(faseAtual)`;
2. se houver video, `VideoControlador.TocarVideo(video)`;
3. aguarda `2s` na coroutine `DigievoluirDepoisDeDelay`;
4. chama `InicializarFase(proximaFase)`;
5. salva `faseAtual`.

Estado implicito:

- ha um estado curto de transicao audiovisual, mas ele ainda nao bloqueia formalmente outras interacoes via sistema central.

## Fluxo 6 - Gameplay Ativo

Este e o estado "normal" de jogo quando nao ha sequencia especial em execucao.

Comportamentos possiveis nesse estado:

- alimentar;
- abrir painel de banheiro;
- abrir painel de dormir;
- chamar regressao;
- disparar nova evolucao;
- interagir com chat bubble;
- acompanhar camera.

Esse estado ainda nao existe como enum ou flag unificada.

## Fluxo 7 - Alimentacao

Disparado por:

- botao chamando `DigiPet.comer()`

Estados implicitos:

- livre para comer;
- comendo;
- cooldown pos-mordida.

Sequencia:

1. se `estaComendo` for `false`, entra em estado de alimentacao;
2. dispara trigger `eat`;
3. instancia alimento em `PontoAlimento`;
4. espera `0.5s`;
5. destroi alimento;
6. espera `2s`;
7. libera novamente `estaComendo = false`.

Efeitos paralelos:

- soma `10` em `comida`;
- quando `comida >= 100`, reseta e mostra banheiro.

## Fluxo 8 - Necessidade de Banheiro

Gatilho:

- `comida >= 100`

Sequencia:

1. `chatBubbleUI.MostrarBanheiro()`;
2. o icone entra em ciclo repetitivo;
3. o jogador pode abrir o painel de banheiro;
4. `PainelBanheiroControlador.RotinaUsarBanheiro()` toca a sequencia;
5. `chatBubbleUI.Parar()`.

Estado implicito:

- existe uma necessidade ativa, mas ela nao vive em estrutura central de dados.

## Fluxo 9 - Dormir

Disparado por:

- `PainelBanheiroControlador.AbrirPainelDormir()`

Sequencia:

1. abre painel;
2. ativa fundo de dormir;
3. toca som inicial;
4. chama `chatBubbleUI.Parar()`;
5. chama `digipet.ExecutarAnimacao("sleep")`;
6. instancia `SleepAura`;
7. chama `PiscarOlhos.FecharOlhos()`;
8. reduz luz principal;
9. fecha painel;
10. inicia audio em loop de sono.

Estado implicito:

- o pet fica em um estado visual de sono, mas nao existe flag central `isSleeping`.

## Fluxo 10 - Acordar

Disparado por:

- `PainelBanheiroControlador.Acordar()`

Sequencia:

1. destroi `SleepAura`;
2. restaura luz;
3. chama `PiscarOlhos.AbrirOlhos()`;
4. chama `digipet.ExecutarAnimacao("awake")`;
5. para o audio de sono.

## Estado da Camera

A camera tambem possui subestados implicitos:

- seguimento normal;
- zoom temporario;
- zoom permanente;
- shake.

Atualmente:

- o zoom permanente e usado na transicao bebe;
- o restante fica disponivel para uso por outros sistemas.

## Estado do ChatBubble

`ChatBubble` possui seu proprio microfluxo:

- invisivel;
- exibindo necessidade;
- oculto temporariamente;
- repetindo;
- parado.

Ele tambem depende de um `alvo` valido vindo do `DigiPet`.

## Gargalos da Implementacao Atual

Os principais problemas do fluxo de estado atual sao:

- estados distribuidos em varios scripts sem fonte unica de verdade;
- ausencia de enum central ou FSM;
- pouca protecao contra acoes simultaneas;
- dependencia de nomes fixos e triggers por string;
- estados como "dormindo" e "usando banheiro" nao sao formalizados;
- interacoes e apresentacao ainda estao muito misturadas.

## Leitura Pratica dos Estados Atuais

Se fosse resumir a implementacao atual em uma forma mais explicita, ela se parece com:

- `FaseAtual`: define forma e fluxo macro
- `InteracaoAtual`: comer, afagar, dormir, banheiro, evoluir
- `SequenciaAtual`: nenhuma, nascimento, digievolucao bebe, video
- `NecessidadeAtiva`: nenhuma ou banheiro

Esses estados existem hoje, mas ainda nao estao representados assim no codigo.

## Direcao Recomendada para uma FSM Futura

Sem reescrever tudo, uma FSM futura poderia introduzir:

- `PetMainState`: `Egg`, `Idle`, `Eating`, `Sleeping`, `UsingBathroom`, `Evolving`, `Transitioning`
- `PetNeedState`: `None`, `Hungry`, `Bathroom`, `Sleepy`
- `PetPhaseState`: indice atual da evolucao

Com isso:

- `DigiPet` continuaria sendo o orquestrador;
- os scripts auxiliares deixariam de inferir estado por efeitos colaterais;
- seria mais facil implementar save, evolucao condicional e comportamento autonomo.
