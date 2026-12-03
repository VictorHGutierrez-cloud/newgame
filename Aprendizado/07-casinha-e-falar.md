# 07 — Como você fez a casinha e o F para falar

## Contexto

Você ainda não estava pronto para modelar e animar como no vídeo de referência.  
Combinamos um passo que dá vida **e** ensina: casa de blocos + Prefab + apertar **F** perto dela.

O Cursor criou três scripts:

| Script | Função |
|---|---|
| `SimpleCottage.cs` | Monta paredes, telhado, porta e chaminé |
| `Interactable.cs` | Texto e alcance do “Falar” |
| `PlayerInteract.cs` | No jogador: acha o perto, mostra prompt, lê F |

## O que você fez no Unity

### Parte A — Casinha

1. Hierarchy → **Create Empty** → nome `House_01`  
2. Posicionou longe do cubo (ex.: `6, 0, 4`)  
3. **Add Component** → `SimpleCottage`  
4. Nos **três pontinhos** ⋮ do componente → **Build Cottage**  
5. Apareceram os filhos: Walls, Roof, Door, Chimney  

### Parte B — Prefab

1. Criou a pasta `Assets/Prefabs` (se ainda não existia)  
2. Arrastou `House_01` da Hierarchy para `Assets/Prefabs`  
3. O objeto na Hierarchy ficou **azul** = virou Prefab  

### Parte C — Interação

1. Em `House_01` → **Add Component** → `Interactable`  
2. (Opcional) editou a **Message** no Inspector  
3. No **Cube** → **Add Component** → `PlayerInteract`  
4. **Play**  
5. Andou até a porta  
6. Viu `[ F ] Falar`  
7. Apertou **F** → texto no topo  

## Resultado

Funcionou. A Eldoria deixou de ser só cenário: o mundo responde quando você chega perto.

## O que você aprendeu neste passo

- **Pai/filho** — `House_01` é o pai; Walls/Roof/Door/Chimney são filhos  
- **Prefab** — carimbo reutilizável; arrastar do Project cria outra casa  
- **Interactable** — qualquer objeto pode “falar” com o mesmo sistema  
- **PlayerInteract** — a lógica de F fica no jogador, não em cada casa  
- Vida sem animação = **lugar + reação**

## Detalhes úteis se for repetir

| Campo | Onde | Efeito |
|---|---|---|
| Message | Interactable | Texto ao apertar F |
| Prompt | Interactable | Texto do tip (`Falar`) |
| Radius | Interactable | Distância para aparecer o tip |
| Interact Key | PlayerInteract | Tecla (padrão F) |

Gizmo: com a casa selecionada, no Scene aparece uma esfera verde no alcance do Interactable.

## Próximo degrau natural

Duplicar 2–3 casas pelo Prefab, ou montar uma ponte de cubos sobre o riacho.
