# Portar para Unity — estado

## Já no Unity 3D (protótipo)

| Peça | Como |
|---|---|
| Andar | `PlayerMove` + CharacterController |
| Câmera alta | `IsoCamera` |
| Marca do herói | `SelectionRing` |
| Falar / ler texto | `Interactable` + `PlayerInteract` (tecla F) |
| Clima / árvores / riacho | `EldoriaLife`, `SimpleStream`, árvores FBX |
| Casa placeholder | `SimpleCottage` + Prefab `House` |
| Ponte | `SimpleBridge` |
| Diário de aprendizado 3D | `Aprendizado/` |

## Ainda só no web (trazer por etapas)

Ordem sugerida (aprender fazendo):

1. **Salvar cena** `Eldoria_Village.unity` (não perder Hierarchy de novo)  
2. Capsule / personagem provisório estável  
3. NPC + diálogo rico (estilo `who/place/topic`)  
4. HUD (vida, mana, ouro, missões)  
5. Combate simples  
6. Inventário / equipamento  
7. Save Unity (PlayerPrefs ou JSON) espelhando campos do save v6  
8. Ofícios / construção (sandbox)  
9. Missões + reputação (living)  

## O que NÃO portar literalmente

- `iso.js` / `render.js` canvas 2D  
- Globais `P`, `SB` como no browser — no Unity preferir componentes / ScriptableObjects  
- 280 KB de JS de uma vez  

## Caminho do web (consulta)

`C:\Users\victo\Desktop\Eldoria`
