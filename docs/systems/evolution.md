# Evolution System

## Controlador Atual

O sistema de evolucao e controlado por `DigiPet`.

Metodo principal:

- `Digievoluir()`

## Fluxo Atual

1. para o `ChatBubble` com `chatBubbleUI.Parar()`
2. calcula `proximaFase = faseAtual + 1`
3. valida se a proxima fase existe em `digimonAtual.fases`
4. escolhe o tipo de transicao com base no indice da proxima fase

## Tipos de Evolucao no Codigo Atual

### 1. Nascimento

Quando `proximaFase == 1`:

- chama `IniciarNascimento()`
- desativa `modeloAtual`
- instancia `sequenciaNascimentoPrefab`
- configura a sequencia para instanciar `digimonAtual.fases[1]`

### 2. Digievolucao Bebe

Quando `proximaFase == 2`:

- chama `IniciarDigievolucaoBebe()`
- desativa `modeloAtual`
- instancia `TransicaoDigievolucaoBebePrefab`
- executa particulas, audio, fade e zoom de camera

### 3. Evolucoes Posteriores

Quando `proximaFase > 2`:

- tenta buscar um video em `VideosDigievolucoes`
- se existir, chama `videoControlador.TocarVideo(video)`
- aguarda `2s`
- chama `InicializarFase(proximaFase)`
- salva a nova fase

## Fonte de Dados

ScriptableObject:

- `Digievolucoes`

Estrutura atual do asset:

- `digimon`
- `fases: GameObject[]`

Observacao importante:

- o asset atual nao contem materiais nem animacoes por fase;
- a documentacao conceitual antiga citava isso, mas o codigo atual ainda nao implementa esses campos.

## Persistencia

A fase atual e salva em:

- `PlayerPrefs["faseAtual"]`

Fluxos que salvam:

- `SalvarFaseAtual()`
- finalizacao de nascimento
- finalizacao de regressao
- finalizacao de evolucao posterior

## Regra Atual de Escolha da Proxima Fase

Hoje a evolucao usa apenas:

- fase atual
- proximo indice do array

Nao existe ainda:

- evolucao condicional por stats
- ramificacao
- escolha de rota evolutiva
- requisitos formais por fase

## Regressao

O sistema tambem tem:

- `Regredir()`

Fluxo:

1. calcula `faseAnterior = faseAtual - 1`
2. valida se esta dentro do intervalo
3. chama `InicializarFase(faseAnterior)`
4. salva

## Contratos Importantes

- o modelo antigo deve ser destruido ou desativado antes da troca;
- os prefabs precisam estar na ordem correta em `Digievolucoes.fases[]`;
- `faseAtual` precisa sempre representar um indice valido;
- o prefab de cada fase precisa obedecer ao contrato descrito em `docs/prefab_contract.md`.

## Limitacoes Atuais

- a logica de evolucao ainda esta fortemente acoplada a indices numericos;
- `Digievoluir()` mistura regra de gameplay e apresentacao;
- nao ha sistema formal para requisitos de evolucao;
- o comportamento muda por `if` de fase, nao por configuracao de dados.
