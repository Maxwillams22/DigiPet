# Documentacao do Projeto DigiPet

Este indice organiza a documentacao atual do projeto para facilitar consulta tecnica e manutencao.

## Visao Geral

- [Resumo do Projeto](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\resumo.txt)
- [Roadmap](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\roadmap.md)
- [Architecture](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\architecture.md)

## Arquitetura e Implementacao Real

- [DigiPet - Contrato Atual do Script Central](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\digipet_api.md)
- [Contrato Atual dos Prefabs de Digimon](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\prefab_contract.md)
- [Configuracao Atual da Cena Principal](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\scene_setup.md)
- [Cena de Selecao de Digimon](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\selection_scene.md)
- [Lacunas de Implementacao](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\implementation_gaps.md)

## Dados

- [Digievolucoes - Estrutura de Dados Atual](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\data\digievolucoes.md)

## Gameplay, Estado e Necessidades

- [Stats e Necessidades - Estado Atual](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\stats_and_needs.md)
- [Fluxo de Estado do Pet - Implementacao Atual](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\state_flow.md)
- [Arquitetura de Save](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\save_architecture.md)

## Sistemas

- [Evolution System](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\evolution.md)
- [Birth Scene](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\birth_scene.md)
- [Cena Dedicada de Nascimento](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\birth_scene_dedicated.md)
- [Cena Dedicada de Digievolucao Bebe](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\digievolucao_bebe_dedicated.md)
- [Feeding System](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\feeding.md)
- [Affection System](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\affection.md)
- [Chat Bubble System](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\chat_bubble.md)
- [Eye Blink](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\eye_blink.md)
- [Camera System](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\camera.md)
- [Video System](C:\Users\maxwi\OneDrive\Documents\Projetos%20Unity\DigiPet\docs\systems\video_system.md)

## Ordem Recomendada de Leitura

Para entender o projeto rapidamente:

1. `docs/resumo.txt`
2. `docs/architecture.md`
3. `docs/digipet_api.md`
4. `docs/prefab_contract.md`
5. `docs/scene_setup.md`
6. `docs/stats_and_needs.md`
7. `docs/state_flow.md`
8. `docs/data/digievolucoes.md`

## Ordem Recomendada Antes de Implementar Features

Antes de mexer no codigo:

1. ler `docs/architecture.md`
2. ler `docs/digipet_api.md`
3. ler `docs/prefab_contract.md`
4. ler `docs/scene_setup.md`
5. ler o documento especifico do sistema em `docs/systems/`
6. consultar `docs/implementation_gaps.md` se houver ambiguidade

## Observacao

Parte da documentacao antiga descreve a visao desejada do projeto. Os arquivos criados recentemente focam mais na implementacao real atual do codigo. Quando houver divergencia entre a visao conceitual e o comportamento atual, vale conferir os scripts antes de alterar sistemas centrais.
