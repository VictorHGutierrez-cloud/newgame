# Sistemas — Eldoria web (mapa mental)

Origem: `Desktop\Eldoria\js\` + `docs\PHASE6.md`.

## Personagem — `P` (`player.js`)

Estado central do jogador:

- Posição `x, y, z` (z = mapa vs caverna no web)  
- `hp`, `mp`, `xp`, `lv`, `gold`, `pot`  
- `bag[]`, `eq{}` (arma, corpo, cabeça…)  
- Cooldowns de ataque/cura, veneno, direção  
- Stats derivados `ST` (atk, def, hp, spd) via `recalc()`  
- `maxHp` / `maxMp` / `need()` (XP para subir)

Save grava posição, stats, bag, eq, drops no chão, efeitos, bloco sandbox.

## Combate / gameplay (`gameplay.js`, `entities.js`, `update.js`)

- Monstros, hits, drops (ouro, poção, item)  
- Cura e poção  
- Eventos: `entity.defeated`, `item.collected`

## Mundo (`world.js`, `worldgen.js`, `pipeline.js`)

- Mapa gerado / tiles  
- Casas, baús (`CHESTS`), fog of war no sandbox  
- Pipeline nomeia estágios; geração ainda é efeito colateral dos scripts

## Input / câmera isométrica (`input.js`, `iso.js`, `render.js`)

- Projeção isométrica no canvas 2D  
- No Unity isso **não** se porta: câmera 3D + CharacterController

## UI (`ui.js`, `windows.js`)

- Diálogos (`who` / `place` / `topic`, botões com `id`)  
- Inventário, tooltips, missões  

## Sandbox / ofícios (`sandbox.js`, `property.js`)

- Materiais `SB.mat`, skills `SB.sk`, relógio `SB.clock`  
- Nós no mapa `NODE`, depleção `DEP`  
- Plantação, forja, construções (`building.placed` / `removed`)  
- Property: ciclo do dia / propriedades `P3.PR`

## Vila viva (`living.js`)

- Reputação, missões do diário, estoque  
- Evento `quest.completed`

## Fundação Fase 6 (`foundation.js`, `hooks.js`, `boot.js`)

- Save versão **6**, migração 1→6, checksum  
- Event bus `ELD.bus`  
- `HOOK.wrap` para estender sem redefinir função à mão  
- Trava de aba / espaços de save  
- QA: testes Node + Chrome `#qa` (60/60 na época da Fase 6)

## Arquivos-chave (web)

```
foundation → boot → hooks
core → iso → world → worldgen → pipeline
items → player → entities → audio → art
gameplay → windows → input → update → render → ui
sandbox_art → sandbox → property → living → integration → main
```

## O que foi debugado / estabilizado na Fase 6

- Hooks com dono único  
- Save com validação (ouro negativo = erro, etc.)  
- Baús por id estável `z:tx:ty`  
- Drops no chão e veneno no save  
- Diálogos por id, não por texto visível  
- Testes automatizados (foundation, hooks, QA browser)
