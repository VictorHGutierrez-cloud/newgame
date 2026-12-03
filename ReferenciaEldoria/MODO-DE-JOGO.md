# Modo de jogo — Eldoria

## Fantasia

Vila / reino isométrico (agora em 3D). Você é **Arthos** (nome no HUD do web). Explora mapa e caverna, combate, fala com NPCs, faz missões, coleta, constrói e pratica ofícios (plantação, forja, etc.).

Referência visual 3D: vila estilizada vista de cima (casas, rio, ponte, anel verde no personagem, câmera alta).

## Loop principal (web)

1. Andar pelo mapa (teclado / joystick virtual)  
2. Atacar monstros, usar cura / poção  
3. Falar com NPCs (tecla F / botão Falar)  
4. Missões no diário  
5. Mochila e equipamento  
6. Ofícios e construções no “sandbox” da vila  
7. Save automático / persistente (IndexedDB + localStorage no web)

## HUD que existia no web

- Nome / nível  
- Barras de vida, mana, XP  
- Ouro e local  
- Painel de missões  
- Barra: Atacar, Cura, Poção, Falar, Mochila  
- Joystick no canto (mobile)

## Controles (web → ideia Unity)

| Ação | Web | Unity hoje |
|---|---|---|
| Andar | WASD / joystick | WASD + CharacterController |
| Atacar | Espaço | ainda não |
| Cura | Q | ainda não |
| Poção | E | ainda não |
| Falar | F | F (`PlayerInteract` + `Interactable`) |
| Mochila | I | ainda não |

## Tom

Casual-RPG, progressão por nível/XP/ouro, mundo “vivo” (reputação, dia, estoque, construções) — não é só um parkour de cubos.
