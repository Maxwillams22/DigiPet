# Eye Blinking

## Controlador Atual

O sistema de piscar olhos e implementado por `PiscarOlhos`.

## Metodo Atual

O script nao troca apenas textura isolada. Ele troca um material especifico dentro do array de materiais do renderer.

Campos principais:

- `rendererDoPersonagem`
- `materialIndex`
- `materialNormal`
- `materialPiscando`
- `duracaoPiscada`

## Fluxo Atual

1. no `Start`, armazena `rendererDoPersonagem.materials` em `materiaisOriginais`
2. inicia a coroutine `Piscar()`
3. espera entre `3` e `5` segundos
4. clona o array de materiais
5. substitui o material no `materialIndex` por `materialPiscando`
6. espera `duracaoPiscada`
7. restaura os materiais originais
8. repete enquanto `podePiscar` for verdadeiro

## Integracao com Sono

O script tambem expoe:

- `FecharOlhos()`
- `AbrirOlhos()`

Esses metodos sao usados por `PainelBanheiroControlador` no fluxo de dormir/acordar.

Fluxo:

- ao dormir, chama `FecharOlhos()`
- ao acordar, chama `AbrirOlhos()`

## Contratos do Modelo

Para funcionar, o modelo precisa ter:

- componente `PiscarOlhos`
- `Renderer` configurado corretamente
- `materialIndex` apontando para o material dos olhos
- `materialPiscando` configurado

## Observacao Importante

A documentacao antiga falava em troca de textura por evolucao. No codigo atual, o comportamento implementado e troca de material dentro de um renderer especifico.

Isso permite:

- blink automatico
- olhos fechados persistentes no sono

Mas exige configuracao correta em cada prefab.
