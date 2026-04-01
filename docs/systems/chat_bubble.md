# Chat Bubble System

## Controlador Atual

O sistema e implementado por `ChatBubble`.

Ele nao calcula necessidades. Ele apenas exibe visualmente a necessidade solicitada por outros scripts.

## Metodos Publicos

- `MostrarFome()`
- `MostrarBanheiro()`
- `Parar()`
- `DefinirAlvo(Transform novoAlvo)`

## Fluxo Atual

1. outro sistema chama `MostrarFome()` ou `MostrarBanheiro()`
2. `ChatBubble` troca o sprite do icone
3. inicia a coroutine `CicloBubble`
4. deixa a bubble visivel por `3s`
5. esconde por `1s`
6. repete indefinidamente ate `Parar()`

## Alvo Visual

O alvo vem de `DigiPet.InicializarFase()`.

Fluxo:

- `DigiPet` procura um child chamado `PontoChatBubble` no modelo atual
- se encontrar, chama `chatBubbleUI.DefinirAlvo(pontoChat)`

Depois disso:

- `ChatBubble.Update()` converte a posicao do alvo para coordenadas do canvas
- atualiza `anchoredPosition` do elemento de UI

## Dependencias

O componente precisa ter:

- `CanvasGroup`
- `Image iconeStatus`
- `Sprite iconeFome`
- `Sprite iconeBanheiro`

O modelo seguido precisa ter preferencialmente:

- child `PontoChatBubble`

## Gatilhos Atuais Encontrados

### Banheiro

Disparado em:

- `DigiPet.comer()` quando `comida >= 100`

Cancelado em:

- `PainelBanheiroControlador.RotinaUsarBanheiro()`
- `DigiPet.Digievoluir()`

### Fome

Existe suporte visual via `MostrarFome()`, mas nao foi encontrado gatilho de gameplay ativo no codigo atual.

## Divergencia com a Documentacao Antiga

A documentacao anterior dizia:

- aparece por `3s`
- reaparece a cada `10s`

No codigo atual:

- aparece por `3s`
- fica oculta por `1s`
- repete indefinidamente

## Limitacoes Atuais

- nao existe um gerenciador central de necessidades;
- a bubble depende de chamadas diretas de outros scripts;
- nao ha fila de necessidades;
- o sistema atual trabalha com um icone por vez.
