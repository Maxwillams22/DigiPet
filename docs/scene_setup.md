# Configuracao Atual da Cena Principal

Este documento descreve o setup esperado da cena principal com base no codigo atual e nas referencias encontradas em `Assets/Scenes/Principal.unity`.

O objetivo e registrar os objetos e ligacoes que a cena precisa ter para o fluxo principal funcionar.

## Papel da Cena Principal

A cena principal concentra:

- estado inicial do jogo;
- alternancia entre tela inicial e ilha;
- instanciacao do Digimon atual;
- UI de botoes;
- chat bubble;
- alimentacao;
- afago;
- banheiro e dormir;
- reproducoes de video;
- nascimento;
- digievolucao bebe;
- camera seguindo o modelo instanciado.

A regra do projeto continua valendo: os fluxos de nascimento e evolucao acontecem na mesma cena.

## Objetos Centrais Necessarios

### 1. Objeto com `DigiPet`

Esse objeto precisa ter referencias preenchidas para:

- `slotDeModelo`
- `digimonAtual`
- `videoControlador`
- `videoDigievolucoes`
- `prefabAlimento`
- `ilha`
- `principio`
- `sequenciaNascimentoPrefab`
- `localNascimento`
- `painelPreto`
- `botoes`
- `TransicaoDigievolucaoBebePrefab`
- `chatBubbleUI`

Fluxo no `Start`:

- le `faseAtual` de `PlayerPrefs`;
- esconde o video;
- desativa `ilha`;
- desativa `principio`;
- chama `ExibirBotoes(faseSalva)`;
- chama `InicializarFase(faseSalva)`.

## 2. Area de gameplay e telas

O `DigiPet` trabalha com pelo menos duas referencias visuais de alto nivel:

- `ilha`
- `principio`

Regra atual:

- fase `0`: `principio` ativo e `ilha` inativa;
- fase maior que `0`: `ilha` ativa e `principio` inativo.

## 3. Slot de instanciacao

`slotDeModelo` e o parent onde os prefabs de `Digievolucoes.fases[]` sao instanciados.

Todos os modelos ativos passam por esse ponto.

## 4. Local de nascimento/transicao

`localNascimento` define onde o prefab de nascimento e o prefab de transicao bebe sao instanciados.

Os prefabs de sequencia nao reaproveitam o `modeloAtual`. Eles controlam a propria apresentacao da transicao.

## 5. UI de botoes

A cena tem botoes ligados diretamente a metodos publicos do `DigiPet`.

Confirmado na cena:

- botao chamando `Digievoluir`
- botao chamando `comer`
- botao chamando `Regredir`

Regra atual:

- `botoes` ficam ativos apenas quando `fase > 0`

## 6. ChatBubble UI

Existe uma UI dedicada para o balcao de necessidade, ligada ao `DigiPet` e a outros sistemas.

Dependencias do `ChatBubble`:

- `CanvasGroup`
- `Image` do icone
- `Sprite` de fome
- `Sprite` de banheiro

Fluxo:

- `DigiPet` tenta localizar `PontoChatBubble` no modelo atual;
- se encontrar, chama `chatBubbleUI.DefinirAlvo(pontoChat)`;
- `ChatBubble` converte a posicao do alvo para coordenadas de canvas a cada frame.

## 7. VideoControlador

A cena precisa conter um objeto com `VideoControlador` configurado com:

- `VideoPlayer`
- `RawImage`
- `RenderTexture`
- `Canvas`
- `CanvasGroup` do painel preto
- `rawImageVideoGO`

O `DigiPet` chama `videoControlador.EsconderVideor()` no `Start`.

Durante digievolucoes de fases posteriores, ele chama `videoControlador.TocarVideo(...)`.

## 8. Camera principal

A camera principal usa `CameraSeguidoraAdaptativa`.

Contrato atual:

- `alvo` deve apontar para o Transform do modelo ou do root seguido;
- o script calcula distancia com base no `Bounds` do alvo;
- o `LookAt` prioriza um child `FocoCamera`;
- se esse ponto nao existir, usa o centro do `Bounds`.

O script tambem suporta:

- zoom temporario;
- zoom permanente;
- shake.

Esses recursos sao usados especialmente na transicao bebe.

## 9. Sequencia de nascimento

O prefab referenciado em `sequenciaNascimentoPrefab` precisa conter `SequenciaNascimento`.

Dependencias observadas:

- `ovoInteiro`
- `ovoRachado`
- `ovoCacos`
- `slotDoBichinho`
- `AudioSource`
- `somRachadura`
- `somCacos`
- `fundoRenderer`
- `pisoRenderer`
- `PainelPretoCanvas`
- `botoes`
- `explosaoOvo`

Fluxo:

1. fade in do fundo 3D;
2. ativa ovo inteiro;
3. fade out do painel preto do canvas;
4. chacoalha duas vezes;
5. troca para ovo rachado;
6. troca para cacos;
7. instancia o bichinho da fase 1;
8. dispara trigger `pulo`;
9. executa explosao do ovo;
10. fecha novamente com fade e encerra a sequencia.

## 10. Transicao de digievolucao bebe

O prefab referenciado em `TransicaoDigievolucaoBebePrefab` precisa conter `TransicaoDigievolucaoBebe`.

Dependencias observadas:

- `digievolucoes`
- `slotDeModelo`
- `somTransicao`
- `particulasPrefab`
- `fundoRenderer`
- `pisoRenderer`
- `PainelPretoCanvas`
- `botoes`
- referencia ao `DigiPet`

Fluxo resumido:

- fade in do fundo;
- zoom permanente na camera;
- instancia modelo antigo;
- fade out do painel preto do canvas;
- toca som e particulas;
- destroi modelo antigo;
- instancia novo modelo;
- fecha com fade;
- chama `digiPet.FinalizarNascimento()`;
- desativa zoom;
- remove a propria sequencia.

Observacao:

- o metodo `FinalizarNascimento()` esta sendo reutilizado para concluir essa transicao tambem.

## 11. Sistema de afago

Na cena existe `AfagoTouch`, com referencia para:

- imagem da mao;
- `DigiPet`;
- camada do bichinho;
- parametros de distancia, tempo e carinho;
- `AudioSource`.

O script visivel `AfagoTouch` mostra a mao em PC e mobile.

Pelo YAML da cena, tambem ha parametros de afeto mais especificos, indicando que o sistema atual depende bastante de configuracao por Inspector.

## 12. Painel de banheiro/dormir

Existe um `PainelBanheiroControlador` com dependencias para:

- `RectTransform` do painel;
- sons de banheiro e sono;
- `FundoBanheiro`;
- `FundoDormir`;
- `DigiPet`;
- `particulasSleepAura`;
- `Light` principal;
- `ChatBubble`.

Fluxos:

- `AbrirPainelBanheiro()` executa rotina de banheiro e chama `chatBubbleUI.Parar()`;
- `AbrirPainelDormir()` executa rotina de sono;
- no sono, o script chama `digiPet.ExecutarAnimacao("sleep")`, instancia `SleepAura`, fecha os olhos com `PiscarOlhos` e reduz a luz;
- `Acordar()` reabre olhos, toca trigger `awake` e interrompe audio de sono.

## Checklist Atual de Cena

Para a cena principal funcionar hoje, o setup minimo deve garantir:

- um objeto com `DigiPet` totalmente configurado;
- um `Digievolucoes.asset` valido;
- um `VideosDigievolucoes.asset` valido;
- `slotDeModelo` funcional;
- `localNascimento` definido;
- `ChatBubble` no canvas;
- `VideoControlador` configurado;
- `CameraSeguidoraAdaptativa` na camera principal;
- botoes da UI apontando para os metodos corretos do `DigiPet`;
- prefab de nascimento configurado;
- prefab de transicao bebe configurado;
- prefabs de fase compatveis com o contrato de prefab.

## Fragilidades Atuais do Setup

Os principais pontos de quebra da cena hoje sao:

- referencias faltando no Inspector;
- child names diferentes do esperado nos prefabs;
- triggers de Animator ausentes;
- `chatBubbleUI` sem alvo correto;
- transicoes visuais dependendo de prefabs bem configurados;
- camera sem `alvo` ou sem `FocoCamera` coerente.

## Direcao Recomendada

No futuro, vale documentar tambem:

- nomes reais dos GameObjects centrais da cena;
- ordem oficial de inicializacao;
- validacoes automaticas em `Awake/OnValidate`;
- setup padrao para novas cenas de teste.
