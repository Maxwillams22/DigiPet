# Birth Scene

## Implementacao Atual

O nascimento acontece na mesma cena principal por meio do prefab de sequencia controlado por `SequenciaNascimento`.

Disparo:

- `DigiPet.IniciarNascimento()`

## Fluxo Atual da Sequencia

1. desativa os botoes da UI
2. faz fade in do fundo preto 3D
3. espera alguns segundos
4. ativa `ovoInteiro`
5. faz fade out do painel preto do canvas
6. aplica fade no ovo inteiro
7. chacoalha o ovo duas vezes
8. troca para `ovoRachado`
9. toca `somRachadura`
10. troca para `ovoCacos`
11. instancia o bichinho em `slotDoBichinho`
12. dispara trigger `pulo` no Animator
13. toca `somCacos`
14. chama `explosaoOvo.Explodir()`
15. fecha a sequencia com fades
16. destroi o objeto da sequencia
17. reativa os botoes

## Dependencias do Prefab

O prefab de nascimento precisa ter:

- `ovoInteiro`
- `ovoRachado`
- `ovoCacos`
- `slotDoBichinho`
- `AudioSource`
- `somRachadura`
- `somCacos`
- `fundoRenderer`
- `pisoRenderer`
- `PainelPretoCanvas`
- `botoes`
- `explosaoOvo`

## Integracao com DigiPet

`DigiPet`:

- desativa `modeloAtual`
- instancia o prefab da sequencia em `localNascimento`
- injeta o prefab da fase 1 com `ConfigurarBichinho(digimonAtual.fases[1])`
- injeta `PainelPretoCanvas`
- injeta `botoes`

## Animacao do Bichinho

O prefab instanciado na sequencia precisa ter:

- `Animator`
- trigger `pulo`

## Observacoes

- a sequencia atual e inteiramente controlada pelo prefab da transicao, nao pelo `DigiPet` frame a frame;
- o nascimento nao troca diretamente do ovo para o modelo final no mesmo objeto, e sim usa uma sequencia encenada;
- todo o fluxo continua acontecendo na mesma cena, como exigido pelo projeto.
