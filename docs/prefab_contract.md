# Contrato Atual dos Prefabs de Digimon

Este documento descreve o que um prefab de Digimon precisa fornecer hoje para funcionar com os scripts existentes.

Ele foi extraido do comportamento atual de `DigiPet`, `CameraSeguidoraAdaptativa`, `PainelBanheiroControlador`, `PiscarOlhos` e demais scripts que interagem diretamente com o modelo instanciado.

## Regra Principal

Cada fase em `Digievolucoes.fases[]` deve apontar para um prefab instanciavel e funcional por si so.

O projeto atual nao trabalha com um modelo fixo na cena sendo reaproveitado. Cada fase e instanciada dinamicamente.

## Estrutura Minima Esperada

Todo prefab de Digimon usado em runtime deve ter:

- um `Animator` no objeto raiz ou acessivel por `GetComponent<Animator>()` no objeto instanciado;
- pelo menos um `Renderer` em si ou nos filhos, para calculo de `Bounds`;
- compatibilidade com parent em `slotDeModelo`;
- escala e orientacao coerentes para a cena principal.

## Children por Nome que os Scripts Procuram

Os scripts atuais usam busca por nome na hierarquia do modelo. Estes pontos sao contratos implicitos obrigatorios ou fortemente recomendados.

### `PontoAlimento`

Usado por:

- `DigiPet.SimularMordidas()`

Funcao:

- receber o `prefabAlimento` como filho temporario durante a animacao de comer.

Se faltar:

- a alimentacao ainda pode disparar a animacao, mas o alimento nao sera mostrado corretamente.

### `PontoChatBubble`

Usado por:

- `DigiPet.InicializarFase()`
- `ChatBubble.DefinirAlvo()`

Funcao:

- definir o alvo visual da bolha de necessidade.

Posicionamento recomendado:

- acima da cabeca ou na regiao onde a bubble deve acompanhar o personagem.

Se faltar:

- a bubble pode nao seguir o Digimon corretamente.

### `FocoCamera`

Usado por:

- `CameraSeguidoraAdaptativa`
- `DigiPet.InicializarFase()`

Funcao:

- ponto de `LookAt` preferencial da camera.

Comportamento atual:

- se nao existir, `DigiPet` tenta criar um automaticamente no centro do `Bounds`.

Recomendacao:

- prefabs finalizados devem trazer esse ponto explicitamente para enquadramento mais estavel.

### `SleepAura`

Usado por:

- `PainelBanheiroControlador`

Funcao:

- ponto de spawn das particulas de sono.

Se faltar:

- o efeito de dormir pode falhar ou aparecer em posicao errada.

## Componentes Especificos em Alguns Modelos

### `PiscarOlhos`

Usado por:

- `PainelBanheiroControlador`

O componente `PiscarOlhos` precisa existir no `modeloAtual` para os fluxos de dormir e acordar funcionarem corretamente.

Contrato do componente:

- `rendererDoPersonagem`
- `materialIndex`
- `materialNormal`
- `materialPiscando`

Se o modelo nao tiver `PiscarOlhos`:

- `FecharOlhos()` e `AbrirOlhos()` vao falhar no fluxo de dormir.

## Animator - Triggers Esperados

Os prefabs precisam expor triggers de `Animator` com estes nomes quando participarem desses fluxos:

- `eat`
- `pulo`
- `sleep`
- `awake`

Observacao:

- nem toda fase precisa necessariamente usar todas as animacoes, mas o projeto atual assume esses nomes em chamadas diretas por string.

## Materials e Renderers

O sistema atual usa renderers para:

- calcular `Bounds` do modelo;
- trocar materiais de olhos em `PiscarOlhos`;
- aplicar fades em sequencias visuais.

Requisitos praticos:

- o renderer referenciado em `PiscarOlhos` deve usar a lista de materiais esperada;
- o indice `materialIndex` precisa apontar para o material correto dos olhos;
- materiais usados em fades devem suportar alteracao de alpha quando necessario.

## Slot e Parenting

Os prefabs de fase sao instanciados como filho de `slotDeModelo`.

Isso significa que o prefab deve:

- funcionar corretamente como child de outro objeto;
- nao depender de estar na raiz absoluta da cena;
- ter pivots e escalas coerentes;
- evitar scripts que assumam mundo absoluto sem necessidade.

## Contrato de Compatibilidade Entre Fases

Para que a troca de fase seja confiavel, todas as fases de um mesmo Digimon deveriam manter consistencia em:

- orientacao geral;
- tamanho relativo;
- nome e funcao dos pontos auxiliares;
- triggers principais do Animator;
- componentes usados por sistemas compartilhados.

Hoje o projeto funciona mais por convencao do que por validacao automatica.

## Riscos Atuais

Os maiores riscos de quebra ao adicionar um novo prefab sao:

- esquecer `PontoAlimento`;
- esquecer `PontoChatBubble`;
- esquecer `SleepAura` em modelos que dormem;
- usar nomes de trigger diferentes;
- configurar `PiscarOlhos` com renderer ou indice incorreto;
- prefab sem `Renderer`, quebrando o calculo de foco da camera.

## Recomendacao de Padrao para Novos Prefabs

Para novos Digimon ou novas evolucoes, a recomendacao pratica e manter pelo menos esta estrutura logica:

- Raiz do prefab com `Animator`
- Child `FocoCamera`
- Child `PontoChatBubble`
- Child `PontoAlimento`
- Child `SleepAura`
- Componente `PiscarOlhos` quando houver suporte a blink/sleep

Mesmo quando algum ponto nao for usado imediatamente, manter essa estrutura reduz fragilidade no pipeline.
