# Affection System

## Implementacao Atual

O sistema de afeto atual esta ligado principalmente ao ovo inicial e e controlado por:

- `CarinhoDetector`
- `AfagoTouch`

## Papel de Cada Script

### `CarinhoDetector`

Responsavel por:

- detectar gesto valido sobre o modelo atual;
- contar progressao de carinho;
- disparar chacoalhos do ovo;
- chamar `Digievoluir()` quando o limite e atingido.

### `AfagoTouch`

Responsavel por:

- mostrar uma imagem de mao acompanhando mouse ou toque;
- funcionar em PC e mobile.

## Fluxo Atual do Carinho

1. o jogador toca fora da UI
2. o sistema inicia o toque e espera `tempoParaMostrarMao`
3. a imagem da mao aparece
4. um raycast e disparado a partir da tela para o mundo
5. o hit precisa acertar algo na `layerBichinho`
6. o alvo atingido precisa ser filho de `digiPet.modeloAtual`
7. se a distancia entre o toque atual e o anterior passar de `distanciaMinima`, conta como carinho valido
8. incrementa `carinhoAtual`
9. em valores definidos em `carinhosParaChacoalhar`, chama `OvoChacoalhante2.ComecarChacoalhar()` e toca som
10. ao atingir `carinhoMaximo`, chama `digiPet.Digievoluir()`

## Parametros Atuais Identificados

Em `CarinhoDetector`:

- `layerBichinho`
- `distanciaMinima`
- `carinhoMaximo`
- `tempoParaMostrarMao`
- `carinhosParaChacoalhar`
- `audioSource`

Em `AfagoTouch`:

- `maoImagem`
- `tempoVisivel`

## Plataforma

O sistema atual suporta:

- mouse no editor/standalone
- toque em mobile

## Escopo Atual

Hoje o affection nao e um sistema continuo de humor ou afeto do pet.

Ele funciona como:

- mecanica de interacao com o ovo;
- gatilho de progressao para evolucao inicial.

## Limitacoes Atuais

- o sistema depende de raycast e layer corretos;
- a progressao de carinho nao e persistida;
- ainda nao ha integracao com um stat central de afeto;
- a documentacao conceitual antiga falava em "area do ovo", mas o codigo atual valida por raycast no modelo e filtro de layer.
