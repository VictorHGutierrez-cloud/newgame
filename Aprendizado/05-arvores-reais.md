# 05 — Como você trouxe árvores de verdade

## Contexto

Você quis trocar os pinheiros de cilindro por modelos reais.  
Perguntou FBX vs OBJ vs GLB vs STL. Decisão:

- **FBX** + pasta de texturas  
- Não OBJ (pesado), não STL (impressão 3D), GLB deste pack era maior sem vantagem  

No site do asset as opções eram `.blend`, `texture.zip`, `.fbx`, `.obj`, `.stl`, `.glb`.  
Você baixou o **FBX** e o **texture.zip**.

## Onde você colocou primeiro (e o problema)

Os arquivos ficaram em:

`C:\Users\victo\Desktop\Assest Novos\realistic trees texture\`

- `Realistic+Trees+.fbx`  
- pasta `texture\` com Bark, Leaf, Branch, etc.  

Isso é pasta de download, **não** a pasta do jogo.  
O Unity só vê o que está dentro do projeto, em `Assets/`.

## O que o Cursor fez

Copiou para:

`Assets/Models/Trees/`

- `RealisticTrees.fbx` (renomeado limpo)  
- `Textures\` (Bark.png, Leaf.png, Branch.png, normals…)  

A pasta `Assest Novos` ficou como backup.

## O que você fez depois que “apareceu”

1. Esperou o Unity importar o FBX (~230 MB — demora)  
2. Confirmou que o arquivo apareceu em `Assets/Models/Trees`  
3. Selecionou o objeto **EldoriaLife** na Hierarchy  
4. No Inspector, campo **Tree Prefab**, arrastou `RealisticTrees`  
5. Preferível: **Tree Count** baixo no começo (`4`–`8`) porque o modelo é pesado  
6. **Play**  

## Resultado do primeiro Play com árvores reais

- Árvores na cena, com sombra — sucesso de malha  
- Folhas em grande parte **claras/bege** — textura ainda não aplicada direito  
- Uma árvore à direita veio mais verde  
- Cubo ainda flutuando um pouco  
- Chão às vezes branco se o Ground Renderer não pegou  

Ou seja: o modelo entrou; o material ainda não.

## Escala (se precisar de novo)

Se a árvore nascer gigante ou minúscula:

- No `EldoriaLife`, campo **Tree Scale** (`0.01`, `0.1`, `1`…)  
- Ou no FBX: Project → `RealisticTrees` → Inspector → **Scale Factor** → Apply  

## Se o FBX tiver várias árvores juntas

1. Arrasta `RealisticTrees` uma vez na Hierarchy  
2. Abre os filhos e acha **uma** árvore  
3. Arrasta esse filho de volta para `Assets/Models/Trees` (vira Prefab)  
4. Usa esse Prefab no **Tree Prefab** (melhor que o pacote inteiro)

## O que você aprendeu neste passo

- Download ≠ importado no Unity; tem que estar em `Assets/`  
- FBX = forma; texturas = cor; material = liga os dois  
- Asset pesado → menos cópias no começo (Tree Count)  
