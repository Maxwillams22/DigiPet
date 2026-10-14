# Cena Dedicada - Digievolucao Bebe para Treinamento

## Objetivo

Mover a animacao `TransicaoDigievolucaoBebe` para uma cena separada, mantendo a mesma animacao e usando fade na ida e na volta.

Fluxo:

1. Na cena principal, quando o Digimon bebe evolui para treinamento, o jogo faz fade para preto.
2. A cena `DigievolucaoBebe` e carregada.
3. A animacao da transicao acontece nessa nova cena.
4. No final, a tela volta para preto.
5. A cena principal e carregada novamente.
6. A cena principal faz fade out e mostra o Digimon ja na fase de treinamento.

## Scripts envolvidos

- `DigiPet`
- `TransicaoDigievolucaoBebe`
- `CenaDigievolucaoBebeState`
- `CenaDigievolucaoBebeControlador`

## O que foi implementado

### DigiPet

Campos novos:

- `usarCenaDedicadaParaDigievolucaoBebe`
- `nomeCenaDigievolucaoBebe`

Ao iniciar essa digievolucao, o `DigiPet`:

- faz fade para preto
- esconde o modelo atual
- registra os dados da transicao em `CenaDigievolucaoBebeState`
- carrega a cena dedicada

Ao voltar, o `DigiPet` consome:

- a fase forcada de retorno
- a flag de fade de retorno

### CenaDigievolucaoBebeState

Armazena temporariamente:

- `Digievolucoes`
- fase atual
- fase nova
- nome da cena de retorno
- flag de fade ao retornar
- fase forcada ao retornar

### CenaDigievolucaoBebeControlador

Configura a cena dedicada:

- encontra `TransicaoDigievolucaoBebe`
- injeta `Digievolucoes`
- injeta fase atual e fase nova
- injeta o nome da cena de retorno

### TransicaoDigievolucaoBebe

Agora funciona nos dois modos:

- antigo: instanciado na `Principal`
- novo: executado em uma cena dedicada

No modo dedicado, ao final:

- marca a fase nova para o retorno
- marca que deve haver fade ao retornar
- carrega a cena principal

## Setup necessario no Unity

### 1. Criar a cena

Crie:

- `Assets/Scenes/DigievolucaoBebe.unity`

### 2. Montar a cena

A cena deve conter a estrutura usada pela `TransicaoDigievolucaoBebe`, por exemplo:

- objeto com `TransicaoDigievolucaoBebe`
- fundo preto 3D
- piso
- `slotDeModelo`
- `particulasPrefab`
- `PainelPretoCanvas`
- `AudioSource` sera criado pelo script

### 3. Adicionar o controlador

Crie um objeto, por exemplo:

- `GameManagerDigievolucaoBebe`

Adicione:

- `CenaDigievolucaoBebeControlador`

No campo `Transicao Digievolucao Bebe`, arraste o objeto da cena que tem o script `TransicaoDigievolucaoBebe`.

### 4. Configurar o DigiPet na Principal

No `DigiPet`:

- marcar `Usar Cena Dedicada Para Digievolucao Bebe`
- definir `Nome Cena Digievolucao Bebe = DigievolucaoBebe`

### 5. Build Settings

Adicionar a cena no `Build Settings`:

- `Assets/Scenes/DigievolucaoBebe.unity`

## Observacoes

- O retorno para a cena principal so salva a nova fase quando a animacao termina.
- Isso evita contaminar o save antes da transicao acabar.
- O fade de retorno usa o mesmo painel preto da `Principal`, assim como no fluxo da cena `Nascimento`.
