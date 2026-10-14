# Birth Scene

## Estado Atual

O nascimento hoje suporta dois modos:

- modo legado: a sequencia acontece a partir de um prefab instanciado pela `Principal`;
- modo atual recomendado: a sequencia acontece em uma cena dedicada `Nascimento`.

O codigo atual do projeto esta preparado para o modo de cena dedicada.

## Disparo

O fluxo comeca em:

- `DigiPet.Digievoluir()`

Quando a proxima fase e `1`, o `DigiPet` chama:

- `DigiPet.IniciarNascimento()`

## Fluxo Atual Recomendado

### 1. Cena Principal

Na `Principal`, o `DigiPet`:

- faz fade in para preto com `painelPreto`;
- esconde `modeloAtual`;
- aguarda o tempo configurado com a tela preta;
- registra os dados do nascimento em `CenaNascimentoState`;
- carrega a cena `Nascimento`.

### 2. Cena Nascimento

Na cena `Nascimento`, o `CenaNascimentoControlador`:

- encontra `SequenciaNascimento`;
- injeta o prefab do Digimon que vai nascer;
- injeta o material do ovo;
- injeta o nome da cena de retorno.

Depois disso, `SequenciaNascimento` executa a animacao:

1. prepara o fundo da cena dedicada
2. revela o ovo com fade out do painel preto
3. chacoalha o ovo duas vezes
4. troca para `ovoRachado`
5. toca `somRachadura`
6. troca para `ovoCacos`
7. instancia o Digimon bebe em `slotDoBichinho`
8. dispara trigger `pulo`
9. toca `somCacos`
10. dispara `explosaoOvo.Explodir()`
11. faz fade in para preto
12. marca a fase `1` para o retorno
13. volta para a cena principal

### 3. Retorno para Principal

Ao voltar para a `Principal`, o `DigiPet`:

- consome a fase forcada registrada em `CenaNascimentoState`;
- inicializa a fase `1`;
- salva essa fase no progresso;
- faz fade out do preto para revelar o Digimon bebe.

## Modo Legado

O modo antigo ainda existe no codigo se:

- `usarCenaDedicadaParaNascimento = false`

Nesse caso, a `Principal` instancia `sequenciaNascimentoPrefab` diretamente em `localNascimento` e a animacao acontece dentro da propria cena principal.

## Dependencias da Cena Nascimento

A cena dedicada precisa conter:

- um objeto com `SequenciaNascimento`
- um objeto com `CenaNascimentoControlador`
- fundo/piso 3D da sequencia
- `PainelPretoCanvas`
- `ovoInteiro`
- `ovoRachado`
- `ovoCacos`
- `slotDoBichinho`
- `AudioSource`
- `ExplosaoOvo`
- referencias de renderers do ovo

## Dependencias do Digimon que Nasce

O prefab instanciado na sequencia precisa ter:

- `Animator`
- trigger `pulo`

## Observacoes

- a fase `1` nao deve mais ser salva antes da cena `Nascimento` terminar;
- isso evita que o jogo contamine o save e pule direto para a transicao de bebe;
- a cena dedicada de nascimento usa um `PainelPretoCanvas` proprio, separado do painel preto da `Principal`.
