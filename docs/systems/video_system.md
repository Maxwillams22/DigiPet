# Video System

## Controlador Atual

O sistema e implementado por `VideoControlador`.

## Responsabilidades

- preparar `VideoClip`
- reproduzir video em `RawImage`
- controlar fade com `CanvasGroup`
- ajustar proporcao da exibicao
- limpar o video ao final

## Dependencias do Componente

- `VideoPlayer`
- `RawImage telaVideo`
- `RenderTexture`
- `Canvas`
- `CanvasGroup panelGroup`
- `rawImageVideoGO`

## Formas de Uso

### `TocarVideo(string nomeDoVideo)`

- carrega o clip via `Resources.Load<VideoClip>("Videos/" + nomeDoVideo)`

### `TocarVideo(VideoClip clip)`

- usa um `VideoClip` ja referenciado

No projeto atual, `DigiPet` usa principalmente a segunda forma, com dados vindos de `VideosDigievolucoes`.

## Fluxo Atual

1. esconde `rawImageVideoGO`
2. para o video anterior
3. limpa `videoPlayer.clip`
4. define o novo clip
5. chama `Prepare()`
6. ao completar o preparo, chama `OnVideoPrepared`
7. executa `PrepararEVidear()`
8. faz fade in do painel preto
9. ajusta a textura em `telaVideo`
10. ajusta proporcao
11. ativa `rawImageVideoGO`
12. toca o video
13. espera o video terminar
14. limpa textura e clip
15. faz fade out do painel preto

## Integracao com Evolucao

`DigiPet.Digievoluir()`:

- consulta `VideosDigievolucoes.GetVideoParaFase(faseAtual)`
- se houver clip, chama `videoControlador.TocarVideo(video)`

## Comportamento Mobile Atual

O ajuste de proporcao:

- considera video base `1440x1080`
- adapta por largura ou altura da tela
- centraliza o `RawImage`
- limita o tamanho ao canvas

## Estado Inicial

No `Awake`:

- `panelGroup.alpha = 0`
- desativa o painel

Em `DigiPet.Start()`:

- chama `videoControlador.EsconderVideor()`

## Limitacoes Atuais

- a proporcao do video esta hardcoded em `1440x1080`
- nao ha estado central dizendo quando o pet esta "em video"
- o bloqueio de input depende do restante da UI, nao de um gerenciador central de transicao
