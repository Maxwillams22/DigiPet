# Cena de Nascimento Dedicada

## Objetivo

Mover a animacao de nascimento do ovo para uma cena separada, mantendo a animacao atual e usando fade na ida e na volta.

Fluxo:

1. Na cena principal, quando a fase 0 evolui para a fase 1, o jogo faz fade para preto.
2. A cena `Nascimento` e carregada.
3. A animacao de nascimento acontece nessa nova cena.
4. Quando a animacao termina, a tela volta para preto.
5. A cena principal e carregada novamente.
6. A cena principal faz fade out do preto e mostra o Digimon ja nascido.

## Scripts envolvidos

- `DigiPet`
- `SequenciaNascimento`
- `CenaNascimentoState`
- `CenaNascimentoControlador`

## O que foi implementado

### DigiPet

- Novo modo opcional para usar cena dedicada de nascimento.
- Campos novos:
  - `usarCenaDedicadaParaNascimento`
  - `nomeCenaNascimento`
- Ao iniciar o nascimento, o `DigiPet`:
  - salva `faseAtual = 1`
  - faz fade para preto usando `painelPreto`
  - registra os dados da transicao em `CenaNascimentoState`
  - carrega a cena de nascimento
- Ao voltar para a cena principal, o `DigiPet` consome o estado de retorno e faz fade out do preto.

### CenaNascimentoState

Armazena temporariamente os dados necessarios entre a cena principal e a cena de nascimento:

- prefab do Digimon que vai nascer
- material do ovo
- nome da cena de retorno
- flag de fade ao retornar

### CenaNascimentoControlador

Controla a cena dedicada de nascimento:

- encontra a `SequenciaNascimento`
- injeta o prefab do Digimon
- injeta o material do ovo
- injeta o nome da cena de retorno
- se nao houver nascimento pendente, volta para a cena padrao

### SequenciaNascimento

A animacao continua igual, mas agora pode encerrar carregando outra cena em vez de destruir apenas o objeto na cena principal.

## Setup necessario no Unity

### 1. Criar a cena `Nascimento`

Crie uma nova cena em:

- `Assets/Scenes/Nascimento.unity`

### 2. Montar a cena

Na cena `Nascimento`, voce precisa ter a mesma estrutura visual usada hoje pela `SequenciaNascimento`, por exemplo:

- objeto com `SequenciaNascimento`
- fundo preto 3D
- piso
- ovo inteiro
- ovo rachado
- ovo quebrado/cacos
- slot do bichinho
- `PainelPretoCanvas`
- `AudioSource`
- referencias de renderers do ovo

### 3. Adicionar o controlador da cena

Na cena `Nascimento`, crie um objeto controlador e adicione:

- `CenaNascimentoControlador`

Preencha:

- `Sequencia Nascimento`: a referencia para o objeto que tem `SequenciaNascimento`
- `Cena Retorno Padrao`: normalmente `Principal`

### 4. Ajustar o DigiPet da cena principal

No objeto com `DigiPet`:

- marque `Usar Cena Dedicada Para Nascimento`
- defina `Nome Cena Nascimento = Nascimento`

### 5. Build Settings

Adicione a nova cena no `Build Settings`:

- `Assets/Scenes/Nascimento.unity`

Ela precisa estar incluida junto com a cena principal.

## Observacoes

- O retorno para a cena principal depende de a fase 1 ja ter sido salva antes de carregar a cena `Nascimento`.
- O sistema de selecao/save atual continua funcionando, porque o `CurrentDigimonSession` e o save continuam na cena principal.
- Se a cena `Nascimento` for aberta diretamente sem estado pendente, o controlador retorna para a cena padrao.
