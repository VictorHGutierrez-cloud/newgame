# 00 — Mapa mental

## Por que este arquivo existe

Antes de clicar em Play, você precisava saber **onde** cada coisa mora. A Eldoria 3D não é o jogo web em `Desktop\Eldoria`. O jogo novo é o projeto Unity em `Desktop\New Game Unit\New Unity Project`.

## O que você já tinha

- Um jogo isométrico no navegador (`Eldoria`) com Arthos, combate, missões  
- Uma foto de referência: vila 3D estilizada, câmera alta, anel verde no personagem  
- Decisão: fazer a Eldoria em **3D** com Unity + Blender + Tripo  

## Três programas (e o papel de cada um)

| Programa | Você usa para | Você ainda não precisa para |
|---|---|---|
| **Unity** | Cena, Play, luz, objetos, testar o jogo | Modelar a casa do zero |
| **Cursor** | Escrever C#, depurar, pedir ajuda | Arrastar Cube na Hierarchy |
| **Blender / Tripo** | Gerar/limpar modelos 3D | Rodar o jogo |

## Pastas do projeto Unity (as que você já mexeu)

| Pasta | O que tem | Você mexe? |
|---|---|---|
| `Assets/` | Tudo seu | Sim |
| `Assets/Scripts/` | `PlayerMove`, `IsoCamera`, `SelectionRing`, `EldoriaLife` | Sim (pelo Cursor) |
| `Assets/Models/Trees/` | FBX e texturas das árvores | Sim (colar arquivos) |
| `Aprendizado/` | Estes diários | Sim (ler) |
| `Packages/` | Cursor Editor, Rider, Visual Studio | Quase não |
| `Library/` | Cache do Unity | Não |
| `.vscode/` | Depurador do Cursor | Só se o Unity estragar o `launch.json` |

## Janelas do Unity que você já usou

1. **Hierarchy** — lista da cena (Main Camera, Directional Light, depois Plane, Cube, EldoriaLife)  
2. **Scene** — editar olhando a cena  
3. **Game** — ver o que o jogador vê (Full HD na sua barra)  
4. **Inspector** — Add Component, Target, Tree Prefab, Height Offset  
5. **Project** — `Assets`, `Scripts`, `Models/Trees`  
6. **Console** — erros e avisos (quando o material falhou, era aqui)  

## Vocabulário que já apareceu na prática

- **GameObject** — Cube, Plane, EldoriaLife  
- **Component** — `PlayerMove`, `IsoCamera`, Mesh Renderer  
- **MonoBehaviour** — script com `Update` / `Start` que o Play executa  
- **Prefab** — cópia reutilizável; ainda estamos usando o FBX direto no campo Tree Prefab  
- **Material** — “pele” do objeto (shader + textura). Rosa = material quebrado  
