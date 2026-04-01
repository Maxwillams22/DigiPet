# DigiPet - Contrato Atual do Script Central

Este documento descreve a interface interna atual do `DigiPet` com base no codigo existente em `Assets/Scripts/DigiPet.cs`.

O termo "API" aqui nao significa API web. Significa o contrato interno que outros sistemas, botoes da UI e fluxos de cena usam para interagir com o pet.

## Papel do DigiPet

`DigiPet` e o controlador central do projeto hoje. Ele concentra:

- carregamento da fase atual via `PlayerPrefs`;
- instanciacao do modelo da fase corrente;
- evolucao e regressao entre fases;
- disparo da sequencia de nascimento;
- disparo da transicao de digievolucao bebe;
- feeding basico;
- integracao com `VideoControlador`;
- integracao com `ChatBubble`;
- controle basico de ativacao do modelo atual;
- disparo de animacoes por trigger.

O script ainda nao usa sistema de eventos nem FSM. A orquestracao e direta.

## Dependencias em Inspector

Campos publicos/serializados atualmente esperados no Inspector:

- `slotDeModelo: Transform`
- `digimonAtual: Digievolucoes`
- `videoControlador: VideoControlador`
- `videoDigievolucoes: VideosDigievolucoes`
- `prefabAlimento: GameObject`
- `ilha: GameObject`
- `principio: GameObject`
- `sequenciaNascimentoPrefab: GameObject`
- `localNascimento: Transform`
- `painelPreto: CanvasGroup`
- `botoes: GameObject`
- `TransicaoDigievolucaoBebePrefab: GameObject`
- `chatBubbleUI: ChatBubble`

Estado interno relevante:

- `modeloAtual: GameObject`
- `faseAtual: int`
- `estaComendo: bool`
- `alimentoInstanciado: GameObject`

## Persistencia Atual

O `DigiPet` salva dados locais via `PlayerPrefs`.

Chaves usadas atualmente:

- `faseAtual`: fase de evolucao atual
- `comida`: progresso acumulado de alimentacao

Fluxo atual:

- no `Start`, o script le `faseAtual` com fallback `0`;
- ao evoluir/regredir, salva `faseAtual`;
- ao alimentar, soma `10` em `comida`;
- quando `comida >= 100`, zera `comida` e dispara `chatBubbleUI.MostrarBanheiro()`.

## Metodos Publicos Atuais

### `void comer()`

Responsabilidade:

- evita chamadas concorrentes com `estaComendo`;
- inicia a coroutine de alimentacao;
- soma progresso na chave `comida`;
- quando `comida >= 100`, reseta a comida e mostra necessidade de banheiro.

Dependencias implicitas:

- `modeloAtual` precisa ter `Animator`;
- o modelo deve conter um child chamado `PontoAlimento`;
- `prefabAlimento` deve estar configurado;
- `chatBubbleUI` deve existir.

Animacao disparada:

- trigger `eat`

### `void andar()`

Hoje esta sem implementacao funcional.

### `void ExibirBotoes(int fase)`

Regra atual:

- se `fase > 0`, ativa `botoes`;
- caso contrario, desativa.

### `void InicializarFase(int fase)`

E o metodo central de setup do modelo.

Responsabilidades:

- alterna `ilha` e `principio` com base na fase;
- destrói `modeloAtual` anterior, se existir;
- instancia o prefab correspondente em `digimonAtual.fases[fase]`;
- define `faseAtual`;
- tenta localizar `PontoChatBubble` no modelo para configurar `chatBubbleUI`;
- garante a existencia de um `FocoCamera` no modelo.

Comportamento observado:

- se o modelo nao tiver `FocoCamera`, o script cria um automaticamente no centro do `Bounds`;
- ha criacao redundante de um `FocoCamera` antes da verificacao do foco existente, o que vale revisar depois;
- o prefab precisa ser compativel com `slotDeModelo`.

### `void Digievoluir()`

Regras atuais:

- para o `ChatBubble`;
- calcula `proximaFase = faseAtual + 1`;
- se a proxima fase for `1`, dispara `IniciarNascimento()`;
- se a proxima fase for `2`, dispara `IniciarDigievolucaoBebe()`;
- para fases posteriores, tenta tocar video correspondente e faz a troca apos delay.

Dependencias:

- `videoDigievolucoes`
- `videoControlador`
- `chatBubbleUI`

### `void Regredir()`

Volta uma fase, se possivel, e salva a nova fase.

### `void SalvarFaseAtual()`

Salva `faseAtual` em `PlayerPrefs`.

### `void IniciarNascimento()`

Responsabilidades:

- desativa `modeloAtual`;
- instancia `sequenciaNascimentoPrefab` em `localNascimento`;
- configura a sequencia com `digimonAtual.fases[1]`;
- injeta `PainelPretoCanvas` e `botoes` no prefab da sequencia;
- define `faseAtual = 1`;
- agenda persistencia por coroutine.

Observacao:

- a sequencia concreta e controlada por `SequenciaNascimento`, nao pelo `DigiPet`.

### `void FinalizarNascimento()`

Reinicializa a fase atual e salva.

Hoje esse metodo tambem e usado ao final da transicao de digievolucao bebe, apesar do nome sugerir apenas nascimento.

### `void IniciarDigievolucaoBebe()`

Responsabilidades:

- desativa `modeloAtual`;
- instancia `TransicaoDigievolucaoBebePrefab` em `localNascimento`;
- injeta `PainelPretoCanvas`, `botoes` e referencia ao proprio `DigiPet`;
- chama `IniciarTransicao(faseAtual, 2)`;
- seta `faseAtual = 2`.

### `void AtivarDigimon()`

Ativa `modeloAtual`.

### `void DesativarDigimon()`

Desativa `modeloAtual`.

### `void ExecutarAnimacao(string animacao)`

Dispara um trigger no `Animator` do modelo atual.

Contrato atual:

- o nome recebido deve existir como trigger no Animator do modelo atual.

## Coroutines Internas Relevantes

### `SimularMordidas()`

Fluxo atual:

- dispara `eat` no `Animator`;
- localiza `PontoAlimento`;
- destroi alimentos antigos filhos desse ponto chamados `AlimentoInstanciado`;
- instancia novo alimento;
- espera `0.5s`;
- destroi o alimento;
- espera `2s`;
- libera nova alimentacao.

### `DigievoluirDepoisDeDelay(int novaFase)`

Espera `2s`, chama `InicializarFase(novaFase)` e `SalvarFaseAtual()`.

## Contratos Implicitos Importantes

Hoje o `DigiPet` depende de varios nomes fixos na hierarquia do prefab:

- `PontoAlimento`
- `PontoChatBubble`
- `FocoCamera`

Tambem depende de triggers de animator com nomes fixos:

- `eat`
- `pulo`
- `sleep`
- `awake`

## Limitacoes Atuais

- nao ha camada separada de estado do pet;
- nao ha `SaveSystem` dedicado;
- nao ha eventos entre sistemas;
- nao ha encapsulamento forte do estado;
- feeding ainda grava progresso diretamente em `PlayerPrefs`;
- `Digievoluir` mistura regra de gameplay com regras de apresentacao;
- o nome `FinalizarNascimento` esta sendo reutilizado em outro fluxo.

## Direcao Recomendada

Sem quebrar o projeto atual, a evolucao natural da API interna seria:

- separar runtime state de persistencia;
- trocar strings fixas por constantes ou wrappers;
- isolar feeding, evolucao e interacoes em sistemas proprios;
- manter `DigiPet` como orquestrador, mas com responsabilidade mais clara;
- introduzir uma estrutura de dados local para stats antes de expandir `PlayerPrefs`.
