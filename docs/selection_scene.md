# Cena de Selecao de Digimon

Este documento descreve a base tecnica adicionada para suportar uma cena separada de selecao de Digimon, com preview visual por prefab.

## Objetivo

Permitir que o jogador:

- escolha um Digimon antes de entrar na cena principal;
- veja um prefab de preview do Digimon selecionado;
- carregue a cena `Principal` ja com o Digimon escolhido.

## Scripts Adicionados

### `DigimonDefinition`

Arquivo:

- `Assets/Data/DigimonDefinition.cs`

Responsabilidade:

- representar um Digimon selecionavel no menu.

Campos atuais:

- `id`
- `displayName`
- `icon`
- `digievolucoes`
- `videosDigievolucoes`
- `eggMaterial`
- `previewPrefab`

### `DigimonSelectionState`

Arquivo:

- `Assets/Scripts/DigimonSelectionState.cs`

Responsabilidade:

- manter em memoria o Digimon escolhido entre a cena de selecao e a cena principal.

Observacao:

- hoje esse estado existe apenas em memoria;
- se o jogo for fechado, a selecao nao persiste automaticamente.

### `SelectionPreviewSpawner`

Arquivo:

- `Assets/Scripts/SelectionPreviewSpawner.cs`

Responsabilidade:

- instanciar e substituir o prefab de preview no menu de selecao.

Campos:

- `previewAnchor`
- `previewRotationEuler`
- `previewScaleMultiplier`
- `rotationSpeedDegreesPerSecond`

### `DigimonSelectionController`

Arquivo:

- `Assets/Scripts/DigimonSelectionController.cs`

Responsabilidade:

- controlar a lista de Digimon disponiveis;
- trocar o preview atual;
- atualizar nome e icone na UI;
- informar se o Digimon vai iniciar ou continuar progresso;
- confirmar a escolha;
- tocar som de confirmacao;
- executar fade de transicao;
- carregar a cena principal.

Metodos publicos:

- `NextDigimon()`
- `PreviousDigimon()`
- `ConfirmSelection()`
- `SelectDigimonByIndex(int index)`
- `ResetSelectedDigimonProgress()`

## Integracao com DigiPet

`DigiPet` agora verifica no `Start()` se existe um Digimon selecionado em runtime.

Fluxo:

1. se houver `DigimonSelectionState.SelectedDigimon`;
2. substitui `digimonAtual`;
3. substitui `videoDigievolucoes`;
4. continua o fluxo normal da cena principal.

Com isso:

- a cena principal continua funcionando como antes;
- se nenhuma selecao existir, o `DigiPet` usa o setup local do Inspector como fallback.

## Como Configurar no Unity

### 1. Criar um asset por Digimon

Para cada Digimon selecionavel:

1. criar um `DigimonDefinition`
2. preencher:
   - `id`
   - `displayName`
   - `icon` opcional
   - `digievolucoes`
   - `videosDigievolucoes`
   - `eggMaterial` para o prefab compartilhado do ovo
   - `previewPrefab`

## 2. Criar a cena de selecao

Criar uma nova cena, por exemplo:

- `Assets/Scenes/SelecaoDigimon.unity`

Objetos recomendados:

- um objeto com `DigimonSelectionController`
- um objeto com `UIButtonSound`
- um objeto com `SelectionPreviewSpawner`
- um `Transform` vazio para `previewAnchor`
- UI com:
  - texto do nome
  - texto opcional de status do slot
  - imagem opcional do icone
  - botao anterior
  - botao proximo
  - botao confirmar
  - um painel preto com `CanvasGroup` para fade de transicao

## 3. Ligar os botoes

No `DigimonSelectionController`:

- botao anterior -> `PreviousDigimon()`
- botao proximo -> `NextDigimon()`
- botao confirmar -> `ConfirmSelection()`
- botao opcional de reset/debug -> `ResetSelectedDigimonProgress()`

## 4. Definir os Digimon disponiveis

No array `availableDigimons`:

- adicionar um `DigimonDefinition` por Digimon selecionavel.

Opcional:

- ligar `slotStatusText` para mostrar se o Digimon selecionado vai iniciar novo progresso, continuar existente ou se o limite de 2 slots foi atingido.

## 5. Configurar o preview

Em `SelectionPreviewSpawner`:

- definir `previewAnchor`
- ajustar `previewRotationEuler`
- ajustar `previewScaleMultiplier`
- ajustar `rotationSpeedDegreesPerSecond`

O `previewPrefab` pode ser um prefab exclusivo para menu ou um prefab de fase existente.

Recomendacao:

- usar um prefab leve, limpo e visualmente representativo da especie.

## 6. Adicionar a nova cena ao Build Settings

Hoje o build so inclui:

- `Assets/Scenes/Principal.unity`

Para a selecao funcionar no fluxo normal, adicione tambem:

- `Assets/Scenes/SelecaoDigimon.unity`

E coloque essa cena antes da `Principal`, se quiser que ela seja a porta de entrada do jogo.

## 7. Configurar som e fade da confirmacao

No `UIButtonSound`:

- configurar `AudioSource`
- configurar `confirmSound`
- opcionalmente configurar `navigationSound`

No `DigimonSelectionController`:

- arrastar a referencia de `UIButtonSound`
- arrastar um `CanvasGroup` de transicao
- ajustar `transitionFadeDuration`
- ajustar `extraDelayAfterConfirmSound`

Sugestao pratica para o fade:

- criar um `Image` preto ocupando a tela toda
- adicionar `CanvasGroup`
- deixar esse objeto desativado inicialmente
- usar esse `CanvasGroup` no campo `transitionCanvasGroup`

## Observacoes Importantes

- esta base ainda nao persiste a escolha do Digimon em save permanente;
- a selecao e passada entre cenas apenas em memoria;
- o preview e um prefab completo instanciado na cena de selecao;
- a configuracao visual fina do preview ainda precisa ser feita no Unity.

## Proximo Passo Natural

Depois dessa base, os proximos avanços mais naturais seriam:

- salvar o Digimon escolhido no save;
- criar um catalogo visual melhor de selecao;
- suportar varios slots de save;
- mover mais dados especificos de especie para `DigimonDefinition`.
