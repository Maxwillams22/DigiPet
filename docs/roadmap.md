# Roadmap - Vpet Digimon

## Objetivo do Projeto

Criar um pet virtual no estilo Digimon com:

- evolucao em multiplas fases;
- interacoes com o pet;
- necessidades e rotina;
- transicoes animadas;
- foco em experiencia mobile;
- simulacao progressiva do ciclo de vida.

## Estado Atual do Projeto

O projeto ja possui uma base funcional jogavel, mas ainda nao tem todos os sistemas centrais de lifecycle e status formalizados.

Hoje ele esta entre:

- um prototipo funcional forte;
- e uma base em consolidacao para sistemas mais complexos.

## Concluido no Codigo Atual

### Base estrutural

- `DigiPet` como controlador central
- instanciacao dinamica de modelos por fase
- `Digievolucoes` como fonte de prefabs por evolucao
- `VideosDigievolucoes` para videos opcionais de transicao

### Evolucao e transicoes

- evolucao basica por indice de fase
- regressao de fase
- nascimento com suporte a cena dedicada
- transicao de digievolucao bebe com suporte a cena dedicada
- videos opcionais em evolucoes posteriores
- efeito sonoro e visual de transicao

### Interacao

- feeding basico
- carinho no ovo com deteccao de gesto
- gatilho de evolucao inicial por carinho

### UI e visual

- `ChatBubble` com suporte a fome e banheiro
- sistema de piscar olhos por troca de material
- video com fade em `CanvasGroup`
- camera adaptativa com zoom e shake

### Rotinas adicionais

- fluxo de banheiro
- fluxo de dormir/acordar

## Em Andamento ou Parcial

Os itens abaixo existem parcialmente, mas ainda nao estao completos como sistemas maduros:

- feeding ainda simples e sem estrutura forte para varios alimentos;
- necessidade de banheiro existe, mas ainda sem stat formal;
- fome existe na UI, mas ainda nao esta conectada a um sistema completo;
- sono existe como fluxo, mas nao como stat estruturado;
- modularidade da base ainda pode melhorar;
- documentacao tecnica esta sendo consolidada agora.

## Alta Prioridade

### 1. Sistema formal de stats

Criar uma estrutura central para dados como:

- fome;
- banheiro;
- energia;
- humor;
- afeto;
- saude ou status.

### 2. Persistencia estruturada

Evoluir do uso direto de `PlayerPrefs` para uma camada dedicada de save com:

- fase atual;
- stats;
- estado do pet;
- dados de rotina relevantes.

### 3. Evolucao condicional

Hoje a evolucao usa apenas o proximo indice do array.

O proximo passo e suportar:

- requisitos por stat;
- possiveis caminhos diferentes;
- regra de evolucao orientada a dados.

### 4. Sistema de necessidades

Conectar de forma consistente:

- stats;
- `ChatBubble`;
- painel de banheiro;
- sono;
- futuros comportamentos autonomos.

## Media Prioridade

### 1. FSM leve

Formalizar estados do pet como:

- ovo;
- idle;
- eating;
- sleeping;
- using bathroom;
- evolving;
- transitioning.

### 2. Sistema de eventos

Reduzir acoplamento entre scripts com eventos para:

- necessidade alterada;
- alimentacao concluida;
- evolucao iniciada;
- evolucao concluida;
- estado alterado.

### 3. Comportamento autonomo

Adicionar:

- idle behaviors;
- acoes aleatorias;
- sistema de prioridade entre rotina e necessidades.

## Baixa Prioridade

### Polish

- melhorar particulas;
- melhorar transicoes visuais;
- melhorar feedbacks sonoros;
- refinar UI.

### Otimizacao

- revisar performance mobile;
- revisar uso de particulas e audio;
- revisar escala e layout de UI em diferentes telas.

## Restricoes que Nao Devem Ser Quebradas

- o fluxo principal do pet deve continuar controlado por `DigiPet`;
- as transicoes dedicadas devem continuar sincronizadas com o save e com o retorno para a `Principal`;
- os modelos devem continuar sendo instanciados dinamicamente;
- `DigiPet` deve continuar sendo o controlador central;
- a camada de dados deve continuar orientada a `ScriptableObjects` quando fizer sentido;
- nao hardcodar dados especificos de cada Digimon em fluxos genericos.

## Riscos Atuais

Os principais riscos tecnicos hoje sao:

- crescimento do projeto sem formalizar stats e estado;
- aumento de dependencias por nomes fixos;
- mistura excessiva de UI, apresentacao e gameplay;
- ampliar `PlayerPrefs` sem uma camada de persistencia melhor;
- adicionar novas formas sem padronizar melhor o contrato de prefab.

## Ordem Recomendada dos Proximos Passos

1. formalizar stats e necessidades
2. criar camada de save
3. definir estado principal do pet
4. refatorar evolucao para suportar regra orientada a dados
5. desacoplar comunicacao entre sistemas
6. expandir comportamento autonomo

## Visao Futura

O alvo de longo prazo continua sendo:

- multiplos Digimon;
- evolucoes ramificadas;
- mais profundidade de interacao;
- simulacao mais completa de rotina e ciclo de vida;
- base tecnica mais segura para crescimento.
