# Lacunas de Implementacao

Este documento lista os detalhes que ainda faltam na documentacao atual e que ajudariam a implementar novas features com mais precisao, menos ambiguidade e menos dependencia de leitura exploratoria do codigo.

## Prioridade Alta

### 1. API real do DigiPet

Falta documentar claramente:

- quais campos publicos e serializados o `DigiPet` possui;
- quais metodos ele expoe para outros sistemas;
- quais responsabilidades ele ja centraliza na pratica;
- qual e o fluxo de inicializacao do script;
- como ele identifica e controla o modelo ativo.

Sem isso, qualquer mudanca em evolucao, feeding, estados ou integracao entre sistemas depende de inspecao direta do codigo.

### 2. Estrutura exata do ScriptableObject Digievolucoes

Falta descrever:

- nome real da classe;
- nome dos campos;
- tipos usados;
- como os estagios sao organizados;
- se ha lista, array, referencia encadeada ou outro formato;
- como materiais, animacoes e prefabs sao associados;
- exemplos reais de um asset configurado.

Hoje a documentacao diz o conceito, mas nao o formato concreto necessario para codificar.

### 3. Regras reais de evolucao

Falta definir:

- como a condicao de evolucao e detectada;
- quais stats ou eventos participam;
- se a evolucao e automatica ou acionada manualmente;
- como a proxima forma e escolhida;
- como futuras evolucoes condicionais devem se encaixar no sistema atual.

Sem isso, so existe o fluxo tecnico de troca de modelo, mas nao a logica de gameplay da evolucao.

### 4. Estrutura dos prefabs de Digimon

Falta documentar:

- quais componentes todo prefab precisa conter;
- onde ficam `Animator`, renderers, pontos de ancoragem e objetos auxiliares;
- se existe hierarquia padrao de ossos ou children;
- como sistemas como feeding, blink e chat bubble localizam mao, cabeca e materiais;
- o que precisa ser garantido para novos Digimon funcionarem no pipeline.

Isso e essencial para manter compatibilidade entre formas e evitar integracoes fragilizadas por nomes manuais.

### 5. Fluxo real da cena principal

Falta explicar:

- quais cenas existem no projeto;
- qual cena e a principal de gameplay;
- em que momento nascimento, gameplay e evolucao acontecem;
- quais objetos obrigatorios precisam existir na cena;
- ordem de inicializacao entre camera, UI, DigiPet e sistemas auxiliares.

Hoje sabemos que tudo ocorre na mesma cena, mas nao o arranjo real dessa cena.

### 6. Convencoes de integracao entre sistemas

Falta registrar:

- como os sistemas se referenciam hoje;
- se usam referencias no Inspector;
- se ha busca dinamica com `Find`, tags ou `GetComponent`;
- se existe singleton ou manager central;
- quais dependencias sao obrigatorias versus opcionais.

Sem isso, qualquer nova feature corre risco de reforcar acoplamento ruim ou repetir padroes inconsistentes.

## Prioridade Media

### 7. Sistema de feeding em nivel tecnico

Falta detalhar:

- como a mao e representada na cena;
- qual transform define o ponto de spawn da comida;
- como o movimento da comida acompanha a mao;
- como o efeito de mordida e feito;
- como multiplos tipos de comida devem ser configurados;
- como feeding afeta stats e estado do pet.

### 8. Sistema de affection em nivel tecnico

Falta esclarecer:

- como o gesto e detectado;
- se usa mouse, touch ou ambos;
- qual e a area de validacao do gesto;
- quais condicoes tornam o gesto valido;
- que feedback visual ou logico acontece ao acertar;
- como esse sistema se adapta a diferentes formas do pet.

### 9. Sistema de chat bubble

Falta especificar:

- qual prefab ou componente desenha a bolha;
- como a necessidade ativa e escolhida;
- se varias necessidades podem coexistir;
- como a fila ou prioridade de alertas funciona;
- como a bolha e ancorada acima da cabeca em modelos diferentes.

### 10. Sistema de eye blink

Falta documentar:

- como as texturas sao mapeadas por evolucao;
- qual renderer/material recebe a troca;
- se a piscada usa instancia de material ou material compartilhado;
- qual a frequencia da piscada;
- como o sistema encontra os olhos em prefabs diferentes.

### 11. Sistema de camera

Falta definir:

- qual script controla a camera;
- qual e o ponto seguido;
- como sao configurados offset, distancia e suavizacao;
- se existem comportamentos especiais para nascimento e evolucao;
- como o enquadramento se adapta ao mobile.

### 12. Sistema de video

Falta detalhar:

- em que fluxo de jogo os videos aparecem;
- como o `VideoControlador` e acionado;
- como a UI e bloqueada ou liberada durante a reproducao;
- quais formatos e fontes de video sao esperados;
- como o fade interage com outras telas.

### 13. Persistencia planejada

Falta definir:

- quais dados devem ser salvos de fato;
- quando salvar e quando carregar;
- onde esses dados viverao em runtime;
- se havera classe de save dedicada;
- como evitar quebrar save em futuras mudancas de estrutura.

## Prioridade Baixa, mas Valiosa

### 14. Estrutura de estados e FSM

Falta registrar:

- se ja existe enum ou estado parcial implementado;
- quais estados devem ser exclusivos;
- quais transicoes sao permitidas;
- quem dispara as transicoes;
- como estados conversam com animacao.

### 15. Estrategia futura de eventos

Falta documentar:

- qual padrao sera usado para eventos;
- quais eventos centrais o projeto deve ter;
- quem publica e quem consome cada evento;
- como isso coexistira com DigiPet como controlador central.

### 16. Estrutura de stats e necessidades

Falta uma definicao concreta de:

- fome;
- humor;
- energia;
- banheiro;
- saude;
- afeto;
- limites, escalas e taxas de consumo;
- impacto de cada stat no comportamento e na evolucao.

### 17. Regras de comportamento autonomo

Falta definir:

- como o pet escolhe acoes idle;
- como necessidades interrompem comportamento;
- como prioridades sao calculadas;
- quais animacoes representam cada comportamento.

### 18. Regras de mobile

Falta documentar:

- plataforma alvo principal;
- padrao de input esperado;
- restricoes de performance;
- resolucoes base e adaptacao de UI;
- limites aceitaveis para fisica, particulas e video.

## Falta de exemplos concretos

Mesmo onde a ideia geral ja esta bem descrita, faltam exemplos reais para acelerar implementacao:

- exemplo de um `Digievolucoes` completo;
- exemplo de prefab de Digimon corretamente montado;
- exemplo de cena principal com os objetos obrigatorios;
- exemplo de fluxo completo de evolucao;
- exemplo de configuracao de feeding;
- exemplo de uma necessidade aparecendo e sendo resolvida.

## Sugestao pratica

Para tornar a documentacao mais util para implementacao, os proximos arquivos ideais seriam:

- `docs/digipet_api.md`
- `docs/data/digievolucoes.md`
- `docs/scene_setup.md`
- `docs/prefab_contract.md`
- `docs/stats_and_needs.md`
- `docs/state_flow.md`

## Resumo

A documentacao atual ja define bem a visao, os principios e os sistemas do projeto. O que mais falta agora nao e direcao conceitual, e sim precisao de implementacao: contratos reais de dados, estrutura concreta de prefabs, API dos scripts centrais, fluxo de cena, regras exatas de estados e integracao entre sistemas. Preencher essas lacunas reduziria bastante o risco de implementacoes inconsistentes e tornaria o desenvolvimento muito mais rapido.
