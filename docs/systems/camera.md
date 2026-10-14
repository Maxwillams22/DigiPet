# Camera System

## Controlador Atual

O sistema de camera e implementado por `CameraSeguidoraAdaptativa`.

## Tipo

- camera em perspectiva

## Comportamento Atual

O script:

- segue um `alvo`
- calcula a distancia com base no tamanho do modelo
- usa movimento suave com `Lerp`
- faz `LookAt` em um ponto preferencial
- suporta zoom temporario
- suporta zoom permanente
- suporta shake

## Calculo de Enquadramento

O enquadramento usa:

- `offset`
- `suavidadeMovimento`
- `margemEscala`
- `distanciaMinima`

O script calcula um `Bounds` com todos os `Renderer` do alvo e usa o maior eixo para ajustar a distancia da camera.

## Foco da Camera

Prioridade atual:

1. child `FocoCamera`
2. centro do `Bounds`

`DigiPet.InicializarFase()` tambem tenta garantir a existencia desse ponto no prefab instanciado.

## Recursos Extras

Metodos publicos:

- `AplicarZoomTemporario(float intensidade, float duracao)`
- `AtivarZoomPermanente(float intensidade)`
- `DesativarZoomPermanente()`
- `IniciarShake(float intensidade, float duracao)`

Uso identificado:

- `TransicaoDigievolucaoBebe` usa zoom permanente durante a sequencia

## Contratos do Modelo

Para melhor enquadramento, o modelo idealmente precisa ter:

- `Renderer` nos filhos
- child `FocoCamera`

## Observacoes

- a camera atual se adapta ao tamanho do modelo automaticamente;
- se o prefab nao tiver `FocoCamera`, o sistema ainda tenta funcionar usando o centro do volume do modelo;
- a documentacao antiga dizia apenas "segue o Digimon com suavidade", mas o sistema real ja tem logica adaptativa e suporte a efeitos de camera.

## Configuracao por Digimon

Alguns Digimons possuem formas e tamanhos muito diferentes, entao os valores globais da camera nem sempre enquadram todos corretamente.

Para configurar a camera individualmente por prefab, adicione o componente:

- `ConfiguracaoCameraDigimon`

Esse componente pode ficar no root do prefab do Digimon ou em qualquer filho dele.

Campos disponiveis:

- `Offset`: direcao/base de posicionamento da camera em relacao ao `FocoCamera` ou ao centro do modelo.
- `Margem Escala`: multiplicador usado para afastar a camera com base no tamanho do modelo.
- `Suavidade Movimento`: velocidade de interpolacao da camera.
- `Distancia Minima`: distancia minima da camera.

Fluxo:

- `CameraSeguidoraAdaptativa` procura `ConfiguracaoCameraDigimon` no Digimon ativo.
- Se encontrar, usa esses parametros.
- Se nao encontrar, usa os parametros padrao configurados na propria camera.

Isso permite ajustar enquadramento por Digimon sem alterar o script da camera e sem depender de valores globais que tentem funcionar para todos os modelos.
