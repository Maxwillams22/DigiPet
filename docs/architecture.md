# Architecture - Vpet Digimon

## Visao Geral

Este projeto e um jogo de pet virtual em Unity 3D inspirado em Digimon.

A arquitetura atual busca ser:

- modular;
- escalavel;
- orientada a dados;
- compativel com instanciacao dinamica de modelos.

Ao mesmo tempo, e importante registrar que a implementacao real ainda esta em uma fase intermediaria: a visao arquitetural ja existe, mas parte do codigo ainda opera com acoplamento direto, `PlayerPrefs` simples e contratos implicitos por nome.

## Estrutura Central Atual

### DigiPet

O `DigiPet` e hoje o controlador central do projeto.

Responsabilidades atuais no codigo:

- carregar a fase atual;
- instanciar o prefab correspondente;
- destruir ou desativar o modelo anterior;
- controlar evolucao e regressao;
- integrar feeding;
- integrar `ChatBubble`;
- integrar `VideoControlador`;
- disparar nascimento;
- disparar transicao de digievolucao bebe;
- coordenar ida e volta de cenas dedicadas de transicao;
- executar animacoes por trigger.

Em outras palavras:

- a arquitetura atual ainda e fortemente centralizada em `DigiPet`.

## Estrutura do Modelo

Cada Digimon e instanciado dinamicamente.

Estrutura logica esperada:

Root GameObject do sistema
  -> `slotDeModelo`
    -> modelo ativo instanciado

Regras atuais:

- nunca editar diretamente um modelo colocado manualmente na cena como se fosse o modelo runtime;
- sempre instanciar o prefab da fase;
- ao trocar de fase, destruir ou desativar o modelo anterior;
- manter compatibilidade com pontos auxiliares exigidos pelos sistemas.

## Camada de Dados Atual

### ScriptableObject `Digievolucoes`

No codigo atual, `Digievolucoes` contem:

- `string digimon`
- `GameObject[] fases`

Ou seja:

- hoje a camada de dados de evolucao ainda e simples;
- ela define a linha de prefabs por fase;
- ainda nao modela materiais, animacoes ou condicoes de evolucao.

Isso e importante porque a visao antiga da arquitetura mencionava mais dados nessa camada do que a implementacao realmente possui.

### ScriptableObject `VideosDigievolucoes`

Tambem existe uma camada de dados separada para videos:

- `VideoClip[] videosPorFase`

Ela e usada nas evolucoes posteriores para tocar um clipe opcional antes da troca de modelo.

### ScriptableObject `DigimonDefinition`

Tambem existe uma camada de dados por Digimon selecionavel, usada pela cena de selecao e pela configuracao em runtime.

Hoje ela pode concentrar:

- identidade visual do Digimon;
- linha evolutiva;
- videos;
- prefab de preview;
- material do ovo compartilhado.

## Comunicacao Entre Sistemas

### Estado Atual

Hoje a comunicacao entre sistemas acontece principalmente por:

- referencias no Inspector;
- chamadas diretas entre scripts;
- busca por filhos com nomes fixos;
- triggers de `Animator` com strings;
- `PlayerPrefs` para persistencia simples.

Exemplos:

- `DigiPet` chama diretamente `chatBubbleUI.MostrarBanheiro()`;
- `PainelBanheiroControlador` chama `digipet.ExecutarAnimacao("sleep")`;
- `CarinhoDetector` chama `digiPet.Digievoluir()`;
- varios sistemas procuram children como `PontoAlimento`, `PontoChatBubble`, `FocoCamera` e `SleepAura`.

### Direcao Futura

A direcao arquitetural desejada continua sendo:

- manter `DigiPet` como orquestrador central;
- reduzir acoplamento com eventos;
- isolar melhor estado, persistencia e apresentacao.

## Sistemas Atuais

Os sistemas que de fato ja aparecem no codigo atual sao:

- evolucao;
- nascimento;
- transicao de digievolucao bebe;
- cena dedicada de nascimento;
- cena dedicada de digievolucao bebe;
- feeding;
- affection/carinho no ovo;
- `ChatBubble`;
- piscar olhos;
- camera adaptativa;
- video de transicao;
- banheiro;
- dormir/acordar.

## Estado e Persistencia

### Estado Atual

Hoje o projeto nao possui uma FSM formal nem uma estrutura central de stats.

O estado esta distribuido entre:

- `faseAtual` em `PlayerPrefs`;
- `comida` em `PlayerPrefs`;
- flags temporarias como `estaComendo`;
- contadores como `carinhoAtual`;
- coroutines de sequencia;
- estados visuais em UI, camera e animacao.

### Persistencia Atual

Atualmente a persistencia e local e simples:

- `PlayerPrefs["faseAtual"]`
- `PlayerPrefs["comida"]`

### Persistencia Planejada

No futuro, o sistema deve evoluir para salvar tambem:

- fase de evolucao;
- stats do pet;
- estado principal;
- outras necessidades persistentes.

## Estado de Modularidade

### O que ja esta modularizado

- varios sistemas possuem scripts proprios;
- a cena usa prefabs de transicao separados;
- dados de fases e videos ja estao em `ScriptableObjects`.

### O que ainda esta acoplado

- `DigiPet` concentra muita regra de runtime;
- varios fluxos ainda dependem de strings e nomes fixos;
- necessidades ainda nao passam por um gerenciador central;
- transicoes misturam logica de gameplay com apresentacao;
- o projeto ainda nao possui eventos ou FSM.

## Regras Criticas da Arquitetura

Estas regras continuam valendo:

- os modelos de gameplay continuam sendo instanciados dinamicamente;
- o runtime principal continua centralizado em `DigiPet`;
- transicoes principais agora podem acontecer em cenas dedicadas quando isso simplifica o fluxo;
- os modelos devem ser instanciados dinamicamente;
- nao hardcodar dados especificos de Digimon fora da estrutura apropriada;
- `DigiPet` deve continuar sendo o controlador central;
- sistemas novos devem evitar aumentar o acoplamento atual.

## Anti-Patterns a Evitar

- referencias diretas desnecessarias entre sistemas paralelos;
- duplicar logica de fase fora do `DigiPet`;
- criar dependencias novas baseadas em nomes magicos sem documentar;
- misturar logica de gameplay com UI de forma irreversivel;
- ampliar o uso direto de `PlayerPrefs` em muitos scripts sem um plano de persistencia.

## Direcao Tecnica Recomendada

Os proximos passos naturais de maturidade tecnica sao:

- formalizar stats e necessidades;
- criar uma camada de save dedicada;
- introduzir uma FSM leve;
- introduzir eventos onde fizer sentido;
- reduzir dependencias por nome fixo;
- documentar melhor contratos de prefab e de cena.

## Resumo

A arquitetura atual do projeto e centralizada em `DigiPet`, orientada a instanciacao dinamica e sustentada por `ScriptableObjects` simples. A visao de longo prazo continua modular e data-driven, mas a implementacao real ainda esta em transicao entre um prototipo funcional e uma base mais madura. Qualquer nova feature deve respeitar a estrutura atual sem reforcar os acoplamentos que o projeto pretende eliminar no futuro.
