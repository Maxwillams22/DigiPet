# Agents Central

## Objetivo

Este arquivo existe para servir como ponto unico de entrada para novas memorias do Codex neste projeto.

Ele nao faz o Codex ler tudo automaticamente por conta propria.
O uso correto e:

1. pedir para o Codex ler `AGENTS.md`
2. pedir para o Codex ler `docs/agents_central.md`
3. so depois continuar a tarefa

## Prompt Recomendado

Use algo proximo disto em uma nova memoria:

```text
Leia primeiro AGENTS.md e depois docs/agents_central.md.
Depois disso, confirme o que entendeu sobre o estado atual do projeto antes de continuar.
```

## Ordem Obrigatoria de Leitura

Depois de ler este arquivo, a ordem recomendada e:

1. `docs/README.md`
2. `docs/architecture.md`
3. `docs/digipet_api.md`
4. `docs/save_architecture.md`
5. `docs/systems/birth_scene.md`
6. `docs/systems/birth_scene_dedicated.md`
7. `docs/systems/digievolucao_bebe_dedicated.md`
8. `docs/systems/camera.md`
9. `docs/systems/menu.md`
10. `docs/data/digievolucoes.md`
11. `docs/prefab_contract.md`
12. `docs/scene_setup.md`

## Estado Atual Minimo

O Codex deve assumir este estado como base atual do projeto, salvo divergencia no codigo:

- `DigiPet` continua sendo o controlador central.
- os modelos continuam sendo instanciados dinamicamente.
- existe selecao de Digimon por `DigimonDefinition`.
- o save suporta ate `2` Digimons ativos.
- o nascimento do ovo suporta cena dedicada.
- a digievolucao de bebe para treinamento suporta cena dedicada.
- a camera suporta configuracao por Digimon com `ConfiguracaoCameraDigimon`.
- existe um novo menu de acoes com `MenuAcoesUI`.
- `PiscarOlhos` continua existindo.
- `PiscarOlhos2` existe para olhos separados.

## Cenas Dedicadas Importantes

O Codex deve considerar que hoje existem dois fluxos dedicados de transicao:

### Nascimento

- origem: `DigiPet.IniciarNascimento()`
- estado compartilhado: `CenaNascimentoState`
- controlador da cena: `CenaNascimentoControlador`
- animacao: `SequenciaNascimento`
- retorno para `Principal` com fase forcada ao retornar

### Digievolucao Bebe

- origem: `DigiPet.IniciarDigievolucaoBebe()`
- estado compartilhado: `CenaDigievolucaoBebeState`
- controlador da cena: `CenaDigievolucaoBebeControlador`
- animacao: `TransicaoDigievolucaoBebe`
- retorno para `Principal` com fase forcada ao retornar

## Regras Importantes

- nao assumir que tudo ainda acontece na mesma cena; isso nao e mais verdade para nascimento e digievolucao bebe.
- nao quebrar o fluxo de save ao voltar das cenas dedicadas.
- nao salvar a fase de transicao cedo demais; a fase correta deve ser consolidada no retorno.
- respeitar a estrutura baseada em `ScriptableObjects`.
- respeitar os pontos auxiliares dos prefabs, como `FocoCamera`, `PontoAlimento`, `PontoChatBubble` e `SleepAura`.

## Quando Houver Duvida

Se houver divergencia entre documentacao antiga e codigo atual:

1. priorizar o codigo atual
2. usar `docs/architecture.md` e os documentos de `docs/systems/` como referencia principal
3. tratar `docs/resumo.txt` como resumo historico, nao como fonte unica de verdade

## Fechamento

Se o Codex leu este arquivo, ele deve continuar a tarefa usando os documentos listados acima como base principal de contexto.
