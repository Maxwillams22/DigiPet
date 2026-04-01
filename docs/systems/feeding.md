# Feeding System

## Controlador Atual

O feeding atual e controlado por `DigiPet` por meio do metodo:

- `comer()`

## Fluxo Atual

1. o jogador aciona o botao que chama `comer()`
2. o sistema impede chamadas simultaneas com `estaComendo`
3. dispara a coroutine `SimularMordidas()`
4. toca trigger `eat` no `Animator` do modelo atual
5. procura um child chamado `PontoAlimento`
6. remove alimentos antigos filhos desse ponto com nome `AlimentoInstanciado`
7. instancia `prefabAlimento` no `PontoAlimento`
8. ajusta a escala do alimento para `0.03`
9. espera `0.5s`
10. destroi o alimento
11. espera `2s`
12. libera nova alimentacao

## Progresso de Alimentacao

Cada chamada de `comer()`:

- le `PlayerPrefs["comida"]`
- soma `10`
- salva novamente

Quando `comida >= 100`:

- zera `comida`
- chama `chatBubbleUI.MostrarBanheiro()`

## Contratos do Prefab

O modelo ativo precisa ter:

- `Animator`
- trigger `eat`
- child `PontoAlimento`

## Sobre o "bite effect"

No codigo atual, o efeito de mordida ainda nao e uma diminuicao progressiva em partes.

O que acontece hoje:

- o alimento aparece no `PontoAlimento`
- espera um curto intervalo
- o alimento e destruido inteiro

## Estado Atual do Sistema

Ja implementado:

- chamada via botao
- animacao de comer
- spawn de alimento
- controle simples de simultaneidade
- acoplamento com necessidade de banheiro

Ainda nao formalizado:

- multiplos tipos de comida via estrutura de dados robusta
- efeito visual de mordidas em etapas
- impacto de feeding em um sistema central de fome
- cooldown padronizado por estado
