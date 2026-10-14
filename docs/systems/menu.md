# Menu de Acoes do Jogo

## Objetivo

Criar um menu inferior de acoes para o jogador acessar comandos do pet, como:

- Comer
- Banheiro
- Dormir
- Acordar
- futuras acoes de cuidado/status

A proposta visual e um menu futurista/holografico, com botao central inferior e painel animado.

## Estrutura Recomendada da UI

No `Canvas` da cena principal:

- `BotaoMenu` (`Button`)
- `PainelMenu` (`Panel` ou `Image`)
  - `BotaoComer` (`Button`)
  - `BotaoBanheiro` (`Button`)
  - `BotaoDormir` (`Button`)
  - `BotaoAcordar` (`Button`, opcional)

No `PainelMenu`, adicionar:

- `CanvasGroup`
- `MenuAcoesUI`

## Script

O menu e controlado por:

- `Assets/Scripts/MenuAcoesUI.cs`

Esse script controla apenas a abertura e fechamento do menu. Ele nao executa diretamente as acoes do jogo.

Isso deixa o menu mais flexivel: cada botao de acao chama diretamente o script que precisa pelo `OnClick` do Unity.

## Configuracao do MenuAcoesUI

No componente `MenuAcoesUI`, preencher:

- `Painel Menu`: o `RectTransform` do `PainelMenu`
- `Canvas Group`: o `CanvasGroup` do `PainelMenu`

Parametros principais:

- `Duracao Animacao`: tempo da abertura/fechamento
- `Deslocamento Fechado`: quanto o painel fica deslocado quando fechado
- `Escala Fechada`: escala usada enquanto fechado
- `Iniciar Fechado`: normalmente ligado

## Ligacao dos Botoes

No `BotaoMenu`:

- `OnClick` -> `MenuAcoesUI.AlternarMenu()`

No `BotaoComer`:

- `OnClick` -> `DigiPet.comer()`
- opcional: adicionar outro evento `OnClick` -> `MenuAcoesUI.FecharMenu()`

No `BotaoBanheiro`:

- `OnClick` -> `PainelBanheiroControlador.AbrirPainelBanheiro()`
- opcional: adicionar outro evento `OnClick` -> `MenuAcoesUI.FecharMenu()`

No `BotaoDormir`:

- `OnClick` -> `PainelBanheiroControlador.AbrirPainelDormir()`
- opcional: adicionar outro evento `OnClick` -> `MenuAcoesUI.FecharMenu()`

No `BotaoAcordar`, se existir:

- `OnClick` -> `PainelBanheiroControlador.Acordar()`
- opcional: adicionar outro evento `OnClick` -> `MenuAcoesUI.FecharMenu()`

## Fluxo Atual das Acoes

- Comer continua sendo responsabilidade de `DigiPet`.
- Banheiro, dormir e acordar continuam sendo responsabilidade de `PainelBanheiroControlador`.
- O menu apenas organiza e anima o acesso a essas acoes.

## Observacoes

- O `CanvasGroup` controla se o painel recebe clique quando fechado.
- O menu nao substitui os sistemas internos; ele apenas centraliza os botoes de acao.
- A direcao visual recomendada e futurista/holografica, com cores neon, transparencia e icones fortes.
- Futuros comandos podem ser adicionados criando novos botoes e ligando o `OnClick` diretamente no sistema responsavel.

## Integracao com Banheiro e Dormir

O `PainelBanheiroControlador` possui um campo opcional:

- `Menu Acoes`

Arraste nele o GameObject raiz do menu novo, por exemplo `MenuAcoes`.

Com isso:

- ao iniciar banheiro, o menu de acoes e escondido;
- ao terminar banheiro, o menu volta se estava ativo antes;
- ao iniciar dormir, o menu de acoes e escondido;
- ao acordar, o menu volta se estava ativo antes.

Antes de esconder o objeto, o controlador chama `MenuAcoesUI.FecharMenuImediato()` para garantir que o painel volte fechado quando for exibido novamente.

Observacao temporaria: no fluxo atual de dormir, o `MenuAcoes` volta quando o painel de dormir fecha, nao apenas quando o Digimon acorda. Isso deixa o comportamento igual ao fluxo de banheiro enquanto a logica final de sono ainda esta em evolucao.
