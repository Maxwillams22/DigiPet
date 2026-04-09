# Digievolucoes - Estrutura de Dados Atual

Este documento descreve a camada de dados usada pelo projeto para definir as fases de um Digimon.

Ele complementa `docs/systems/evolution.md`. O documento de sistema explica o fluxo da evolucao. Este documento explica o contrato tecnico do dado que alimenta esse fluxo.

## Visao Geral

O projeto usa um `ScriptableObject` chamado `Digievolucoes` para representar a linha evolutiva de um Digimon.

Hoje esse asset e a principal fonte de verdade para:

- nome do Digimon;
- lista de prefabs correspondentes a cada fase.

O `DigiPet` consome diretamente esse asset para instanciar o modelo correto em cada fase.

## Classe Atual

Arquivo:

- `Assets/Data/Digievolucoes.cs`

Definicao atual:

```csharp
[CreateAssetMenu(fileName = "Digievolucoes", menuName = "Scriptable Objects/Digievolucoes")]
public class Digievolucoes : ScriptableObject
{
    public string digimon;
    public GameObject[] fases;
}
```

## Campos Atuais

### `digimon`

Tipo:

- `string`

Funcao:

- identifica o nome da linha evolutiva.

Uso atual:

- serve como dado descritivo;
- nao foi encontrado uso direto relevante desse campo na logica principal atual.

### `fases`

Tipo:

- `GameObject[]`

Funcao:

- armazenar os prefabs de cada fase do Digimon em ordem.

Uso atual:

- `DigiPet.InicializarFase(fase)` instancia `fases[fase]`;
- `DigiPet.Digievoluir()` calcula a proxima fase com base em `faseAtual + 1`;
- `SequenciaNascimento` recebe `fases[1]` como o Digimon que nasce;
- `TransicaoDigievolucaoBebe` usa `fases[faseAtual]` e `fases[faseNova]` para a reencenacao da transicao.

## Interpretacao do Array

O array `fases[]` e tratado como uma sequencia ordenada por indice.

Regra atual:

- cada indice representa uma fase de evolucao;
- `faseAtual` salvo no jogo corresponde diretamente ao indice do array.

Fluxo pratico:

- `0` -> forma inicial
- `1` -> forma apos nascimento
- `2` -> forma apos digievolucao bebe
- `3+` -> proximas evolucoes com video opcional

Observacao importante:

- o codigo nao usa enum para representar fases;
- o indice numerico e o contrato principal entre persistencia, `DigiPet` e o asset.

## Asset Atual Encontrado

Arquivo:

- `Assets/Data/Digievolucoes.asset`

Configuracao atual encontrada:

- `digimon: Agumon`
- `fases`: 7 prefabs configurados

Conclusao pratica:

- a linha evolutiva atual documentada no projeto tem 7 fases configuradas;
- o sistema espera que os prefabs estejam em ordem correta no array.

## Como o `DigiPet` Consome o Asset

### Inicializacao

No carregamento da cena:

- `DigiPet` le `faseAtual` de `PlayerPrefs`;
- usa esse valor como indice em `digimonAtual.fases[fase]`.

### Evolucao

Ao evoluir:

- calcula `proximaFase = faseAtual + 1`;
- verifica se `proximaFase < digimonAtual.fases.Length`;
- instancia o prefab da nova fase direta ou indiretamente, dependendo do tipo de transicao.

### Regressao

Ao regredir:

- calcula `faseAnterior = faseAtual - 1`;
- se estiver dentro do intervalo valido, reinstancia a fase anterior.

## Regras Implicitas do Contrato

O `Digievolucoes` atual tem regras implicitas importantes:

- o array deve estar em ordem cronologica de evolucao;
- nenhum indice usado pelo jogo deve ficar vazio;
- todos os prefabs precisam ser instanciaveis;
- todos os prefabs precisam obedecer ao contrato descrito em `docs/prefab_contract.md`;
- a quantidade de videos em `VideosDigievolucoes` deve ser compativel com a quantidade de transicoes desejadas.

## O que o Asset Ainda Nao Modela

Hoje `Digievolucoes` ainda nao contem:

- materiais por fase;
- animacoes por fase;
- condicoes de evolucao;
- requisitos de stats;
- caminhos ramificados;
- dados de UI;
- metadados de camera;
- dados de pontos auxiliares.

Isso e importante porque a documentacao conceitual antiga mencionava materiais e animacoes como parte da estrutura, mas o `ScriptableObject` atual ainda nao implementa esses campos.

## Divergencia Entre Documentacao e Codigo

A documentacao de visao do projeto dizia que `Digievolucoes` definiria:

- estagios de evolucao;
- prefabs;
- materiais.

No codigo real de hoje, o asset contem apenas:

- `digimon`
- `fases`

Ou seja:

- o projeto ainda e data-driven para a lista de fases;
- mas materiais e animacoes ainda nao foram formalizados nessa camada de dados.

## Riscos Atuais

Os principais riscos de erro com `Digievolucoes` hoje sao:

- ordem errada dos prefabs no array;
- fase salva em `PlayerPrefs` fora do intervalo;
- prefab nulo em algum indice;
- prefab sem compatibilidade com os scripts atuais;
- crescimento futuro do sistema sem evoluir a estrutura do asset.

## Recomendacoes Para Uso Atual

Ao editar ou criar um novo asset `Digievolucoes`:

- mantenha a ordem das fases consistente com a progressao esperada;
- confirme se cada prefab funciona no `slotDeModelo`;
- confirme se cada prefab contem os pontos auxiliares esperados;
- confirme se os triggers de animacao usados pelo jogo existem;
- confirme se o array nao tem lacunas.

## Possivel Evolucao da Estrutura

Se o projeto avancar para evolucao condicional e multiplas linhas evolutivas, uma estrutura mais rica pode ser necessaria.

Exemplo de direcao futura:

- trocar `GameObject[] fases` por uma lista de objetos de fase;
- cada fase conter:
  - id da fase;
  - prefab;
  - materiais opcionais;
  - video opcional;
  - requisitos de evolucao;
  - referencia para proximas fases possiveis.

Mas isso ainda nao faz parte da implementacao atual.

## Resumo

Hoje `Digievolucoes` e um `ScriptableObject` simples e central para o projeto. Ele define, por ordem de indice, quais prefabs representam cada fase do Digimon. Toda a logica de carregamento de fase, evolucao e regressao depende desse array. A estrutura atual e suficiente para o pipeline existente, mas ainda nao modela materiais, animacoes ou condicoes de evolucao.

## Relacao com `DigimonDefinition`

No estado atual do projeto:

- `Digievolucoes` define a sequencia de prefabs por fase;
- `DigimonDefinition` define os dados de selecao e variacoes por especie.

Isso significa que materiais especificos do ovo, por exemplo, nao precisam ficar em `Digievolucoes`. Eles podem ser definidos em `DigimonDefinition` e aplicados dinamicamente sobre o prefab compartilhado da fase inicial e da sequencia de nascimento.
