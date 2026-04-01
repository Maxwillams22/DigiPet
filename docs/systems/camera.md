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
