# Eldoria — Fase 6

A base jogável da Fase 5 está em `archive/phase5-baseline/`. Nada dessa cópia foi apagado. O jogo que abre em `index.html` é a versão migrada.

## O que esta fase fez

A geração de arte, o combate, a IA, o mapa e as profissões continuam nos mesmos arquivos. Reescrever esses 280 KB de uma vez quebraria o jogo. A fase atacou o que tornava o código frágil:

- Funções redefinidas à mão (`var antiga=update; update=function...`) passaram por `HOOK.wrap(nome, dono, fn)`. A ordem continua sendo a ordem de carregamento. Dono repetido no mesmo gancho é erro.
- Save, migração, soma de verificação, projeção isométrica, eventos e trava de aba moram em `js/foundation.js`. O navegador carrega esse arquivo como script clássico, para o jogo continuar abrindo em arquivo local. O Node importa o mesmo arquivo nos testes.
- O save subiu da versão 5 para a 6.
- Diálogos novos usam `id` no botão e `who` / `place` / `topic` no diálogo. O texto visível deixou de ser a chave da plantação e da forja.

## O que não foi feito

Estes itens não estão concluídos:

- Os sistemas de jogo não viraram um grafo de `import`/`export`. Script clássico ainda é o que permite abrir o `index.html` sem servidor. Módulo ES nativo no `<script type="module">` falha em `file://`.
- Itens, receitas, NPCs e missões continuam em JavaScript. Várias definições carregam função (`lock`, `req`, recompensa). Separar isso em JSON sem um carregador síncrono mudaria a inicialização.
- A geração do mundo ainda acontece como efeito colateral dos scripts. `js/pipeline.js` só nomeia os estágios e falha se o mapa base não existir. Não redesenha o mundo.
- Não houve segunda aba real no navegador. A regra da trava foi testada em Node, com relógio falso.
- O reload de uma partida já salva, só para conferir o ouro no chão de volta na tela, não foi um caso separado. O teste de navegador conferiu o JSON gravado.

## Arquivos novos

| Arquivo | Papel |
|---|---|
| `js/foundation.js` | Projeção, eventos, validação, migração v1–v6, trava de aba |
| `js/hooks.js` | Registro único de extensão |
| `js/pipeline.js` | Lista ordenada dos estágios do mundo |
| `test/foundation.test.js` | Testes de save, iso, evento e trava |
| `test/hooks.test.js` | Ordem dos ganchos |
| `tools/run-qa.mjs` | Lê o resultado do `#qa` pelo Chrome |
| `archive/phase5-baseline/` | Cópia anterior, para voltar atrás |

`index.html` carrega `foundation.js` e depois `boot.js`.

## Dependências

```
index.html
  foundation.js          não depende do jogo
  boot.js                save, tela de título, trava, carrega o resto
    hooks.js
    core → iso → world → worldgen → pipeline
    items → player → entities → audio → art
    gameplay → windows → input → update → render → ui
    sandbox_art → sandbox → property → living → integration → main
```

`foundation` não importa gameplay. `iso.js` só delega a conta para `ELD.iso`. O restante ainda lê estado global (`P`, `SB`, `maps`). Isso é dívida, não uma fronteira nova.

## Quem mexe em quê

| Estado | Dono | Outros |
|---|---|---|
| `P` | `player.js` | combate, movimento, save |
| `SB`, `NODE`, `DEP` | `sandbox.js` | property e living leem e gravam materiais |
| `P3.PR` | `property.js` | living lê o dia |
| `L4.L` | `living.js` | reputação, missões, estoque |
| `SAVE` | `boot.js` | grava o objeto montado por `save()` |
| `ELD.bus` | `foundation.js` | só notifica; a regra do jogo não depende do ouvinte |

## Eventos

Ouvinte repetido com a mesma função é ignorado. `on` devolve uma função que remove o ouvinte.

| Evento | Quando | Carga |
|---|---|---|
| `entity.defeated` | um monstro morre | `type`, `x`, `y`, `z` |
| `item.collected` | o jogador pega um drop | `kind`, `x`, `y`, `z` |
| `quest.completed` | missão do diário entregue | `id` |
| `building.placed` | construção entra no terreno | `id`, `kind`, `x`, `y` |
| `building.removed` | construção sai | `id`, `kind` |

Combate, coleta e ofício continuam chamando a função seguinte direto. O evento não substitui essa chamada.

## Ganchos

`HOOK.wrap(nome, dono, function (next, ...args) {})`. O registro mais novo é o de fora. `next` chama o de dentro. Dono repetido no mesmo nome lança erro na carga.

Donos, de dentro para fora, nos nomes que antes eram reescritos à mão: `sandbox-art`, `sandbox`, `property`, `living`, `integration`.

`integration` no `toggleInv` não chama `next`. Era assim antes: a mochila da Fase 5 substituiu a da Fase 3 em vez de embrulhá-la. `closeAll` fecha o baú aberto.

## Inicialização

1. `foundation.js` publica `ELD`.
2. `boot.js` abre IndexedDB, oferece os três espaços e a migração do save antigo `reino_de_ferro_v2`.
3. Ao entrar num espaço, a aba pega a trava `eldoria_lock_<espaço>`.
4. Os scripts do `MODS` carregam em ordem. Cada um registra os ganchos no final do arquivo.
5. `main.js` começa o quadro. `update`, `draw` e `ui` já são a cadeia completa.

## Save

Versão atual: **6**.

Registro no IndexedDB e espelho no `localStorage`, com soma FNV-1a. Três backups. Isso já existia. A soma detecta arquivo corrompido. Não é proteção contra alguém editando o próprio save.

Validação passou a olhar mochila, slot de equipamento, construções, reputação, drops e efeitos. Campo ausente em save antigo não vira erro. Valor impossível, como ouro negativo ou drop sem tipo, vira erro. O teste antigo `{lv:999, gold:-5}` continua com exatamente dois erros.

Migração:

| De | O que entra |
|---|---|
| 1 | bloco `sb` |
| 2 | qualidade dos itens e `sb.p3` |
| 3 | `sb.p4` |
| 4 | tempo jogado e `pr` |
| 5 | `ground: []`, `fx`, baús por id. Índice que não existe na tabela atual é rejeitado e não é atribuído a outro baú |

Baú passa a ser `z:tx:ty` (`0:58:29`), na mesma ordem de `CHESTS` em `worldgen.js`. `ELD.CHEST_AT` tem de bater com essa tabela. O teste `#qa` confere isso. Reordenar o array sem atualizar os dois lados reprova o teste.

Também grava:

- `ground`: até 40 drops já no chão (ouro, poção, item). No load eles nascem parados. A física do quique não volta.
- `fx.bf`: efeitos cujo prazo é o relógio do mundo (`SB.clock`).
- `fx.venomLeft`: milissegundos de veneno que ainda faltavam.

Não grava monstros vivos, projéteis, nem a coleta no meio do gesto. Morrer ou fechar no meio do corte perde esse gesto, como antes.

A mochila no load aceita até 60 itens. Antes cortava em 20 e podia apagar a bolsa de 30 espaços.

## Duas abas

A aba grava `eldoria_lock_<espaço>` com um id próprio e renova a cada 2 segundos. Outra aba só entra se a trava tiver mais de 8 segundos, ou se a pessoa confirmar **Assumir este espaço**. Quando a trava muda de dono, a aba antiga desliga `SAVE.disabled` e para de gravar. Há aviso no log.

Isso não foi exercitado com duas janelas. A regra está em `ELD.lock` e nos testes de Node.

## Como voltar atrás

Copiar `archive/phase5-baseline/js` e o `index.html` de lá por cima da pasta atual. Saves da versão 6 continuam legíveis só nesta versão. Um save 6 aberto na Fase 5 não entende `ground` e `fx`, mas o personagem antigo ainda está nos campos que a Fase 5 já lia.

## Testes executados

Node, `node --test test/foundation.test.js test/hooks.test.js`: **12 passaram, 0 falharam.**

Chrome headless 157, `http://127.0.0.1:8765/index.html#qa`, lido por `tools/run-qa.mjs`: **60 de 60 passaram, 0 falharam.** A lista antiga tinha 56. Entraram baú estável, ouro no chão, efeito temporário e ganchos sem dono duplicado. A plantação passou pelo `data-act="plant:wheat"`.

Não rodei Firefox nem Safari. Não abri duas abas. Não recarreguei um slot de verdade depois do teste automático. O espaço usado foi `qa`, criado vazio para o teste.

## Dívida, em ordem

1. Tirar `P`, `SB` e `maps` do global e entregar esse estado para quem precisa.
2. Partir `art.js`, `render.js`, `property.js` e `living.js` sem mudar o que o jogador vê.
3. Dados de receita e missão em estrutura estável, com a função de regra ao lado, não dentro do texto.
4. O pipeline de mundo passar a chamar os geradores, em vez de só listá-los.
5. Teste de duas abas e de reabrir um save com drop e veneno.
