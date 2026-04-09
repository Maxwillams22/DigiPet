# Arquitetura de Save

Este documento descreve a arquitetura de save implementada para suportar ate 2 Digimons ativos com progresso independente.

## Objetivo

Permitir que o jogador:

- tenha ate 2 Digimons ativos ao mesmo tempo;
- continue um Digimon ja iniciado;
- inicie outro Digimon diferente se ainda houver vaga;
- seja bloqueado ao tentar iniciar um terceiro Digimon sem liberar slot;
- mantenha progresso separado por Digimon.

## Estrutura de Dados

### `PlayerSaveData`

Arquivo:

- `Assets/Scripts/PlayerSaveData.cs`

Responsabilidade:

- representar o save principal do jogador.

Campo atual:

- `List<DigimonProgressData> activeDigimons`

### `DigimonProgressData`

Arquivo:

- `Assets/Scripts/DigimonProgressData.cs`

Responsabilidade:

- armazenar o progresso individual de um Digimon.

Campos atuais:

- `digimonId`
- `faseAtual`
- `stats`
- `lifecycleState`
- `createdAtUtc`
- `lastUpdatedAtUtc`

### `DigimonStatsData`

Arquivo:

- `Assets/Scripts/DigimonStatsData.cs`

Responsabilidade:

- armazenar stats persistidos do Digimon.

Campos atuais:

- `comida`
- `fome`
- `banheiro`
- `energia`
- `humor`
- `afeto`

### `DigimonLifecycleState`

Arquivo:

- `Assets/Scripts/DigimonLifecycleState.cs`

Estados atuais:

- `Active`
- `Dead`
- `Finished`

## Persistencia

O save usa JSON em arquivo local.

Arquivo:

- `Assets/Scripts/SaveSystem.cs`

Local de persistencia:

- `Application.persistentDataPath/player_save.json`

Constante atual:

- `MaxActiveDigimons = 2`

## Responsabilidades do `SaveSystem`

O `SaveSystem` atualmente:

- carrega o save do jogador;
- salva o arquivo JSON;
- busca progresso ativo por `digimonId`;
- verifica se ainda existe slot livre;
- cria progresso novo;
- atualiza timestamp de progresso;
- insere ou substitui progresso na lista;
- remove o progresso de um Digimon por `digimonId`.

## Sessao Atual Entre Cenas

Arquivo:

- `Assets/Scripts/CurrentDigimonSession.cs`

Responsabilidade:

- manter em memoria o Digimon selecionado e o progresso carregado para a sessao atual.

Campos atuais:

- `SelectedDefinition`
- `SelectedProgress`

## Integracao com a Cena de Selecao

Fluxo planejado e implementado:

1. a tela de selecao pega o `DigimonDefinition`;
2. carrega o `PlayerSaveData`;
3. procura um progresso ativo com o mesmo `digimonId`;
4. se existir, continua esse progresso;
5. se nao existir e houver vaga, cria um novo progresso;
6. se nao existir e nao houver vaga, bloqueia a entrada;
7. grava a sessao em `CurrentDigimonSession`;
8. carrega a cena principal.

## Integracao com o DigiPet

Comportamento implementado:

- se existir `CurrentDigimonSession.SelectedDefinition`, o `DigiPet` substitui o `digimonAtual` local pelo Digimon selecionado;
- se existir `CurrentDigimonSession.SelectedProgress`, o `DigiPet` usa `faseAtual` e `stats.comida` desse progresso;
- ao salvar fase ou comida, o `DigiPet` atualiza o `SaveSystem`.

Fallback atual:

- se nao houver sessao carregada, o projeto continua funcionando com `PlayerPrefs`, preservando compatibilidade com o fluxo anterior.

## Regras de Jogabilidade

- o jogador pode ter no maximo 2 Digimons ativos;
- se escolher um Digimon ja ativo, entra no progresso existente;
- se escolher um Digimon novo e ainda houver vaga, cria novo progresso;
- se tentar um terceiro Digimon sem vaga, a selecao bloqueia a entrada.

## O Que Ainda Falta

- interface para apagar um slot ativo;
- interface para mostrar quais Digimons ja estao ativos;
- liberar vaga automaticamente quando um Digimon morrer ou finalizar ciclo;
- migrar mais dados do `PlayerPrefs` para `DigimonStatsData`;
- salvar e restaurar mais estados do pet.

## Reset de Progresso para Desenvolvimento

Hoje existe suporte para resetar o progresso salvo de um Digimon especifico:

- `SaveSystem.ResetDigimonProgress(string digimonId)`

Na cena de selecao, o `DigimonSelectionController` tambem expoe:

- `ResetSelectedDigimonProgress()`

Uso esperado:

- selecionar um Digimon na tela de selecao;
- acionar esse metodo por um botao de debug ou desenvolvimento;
- o slot salvo daquele Digimon e removido do JSON;
- ao confirmar novamente, um progresso novo e criado a partir da fase inicial.
