# 03 — Como você colocou o anel verde

## Contexto

Na foto da vila, o personagem tem um **círculo verde no chão**.  
Serve para achar “você” na vista de cima. Pedimos: primeiro documentar o aprendizado, depois o anel.

Aí nasceu esta pasta `Aprendizado/` e o script `SelectionRing.cs`.

## O que o Cursor fez

Criou `Assets/Scripts/SelectionRing.cs`.  
No `Start`, o script cria um cilindro bem achatado (disco), pinta de verde semi-transparente e cola como filho do personagem.  
No `LateUpdate`, mantém o disco no chão sob o cubo, sem girar com o personagem.

## O que você fez no Unity

1. Esperou o Unity importar o script novo  
2. Selecionou o **Cube** na Hierarchy  
3. Inspector → **Add Component** → **SelectionRing**  
4. Apertou **Play**  

## Ajuste que você precisou fazer

O disco não nasceu na altura perfeita. Você mexeu no **Height Offset** no Inspector.

Por quê? O script desenha perto do Y do chão. Se o Plane ou o cubo estiverem um pouco acima/abaixo, o disco “briga” com o chão (z-fighting) ou flutua. O offset corrige.

Outros campos úteis:

| Campo | O que muda |
|---|---|
| Radius | Tamanho do círculo |
| Color | Tom do verde |
| Height Offset | Altura do disco |

## Resultado

Você: “perfeito! :)” — anel ok, e ficou claro que cubo ≠ filho do plano.

## O que você aprendeu neste passo

- Um script pode **criar** objetos sozinho no Play (não precisa criar o cilindro na Hierarchy)  
- Valores no Inspector existem para afinar sem reeditar código  
- “Colado no personagem” pode ser filho na Hierarchy **ou** só seguir a posição por código  
