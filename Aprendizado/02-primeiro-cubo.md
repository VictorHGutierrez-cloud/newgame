# 02 — Como você fez o primeiro cubo andar

## Contexto

A foto de referência pedia personagem + câmera alta.  
Ainda não havia modelo de herói. Combinamos: **cubo no chão + WASD + câmera seguindo**.

O Cursor criou dois scripts em `Assets/Scripts/`:

- `PlayerMove.cs`  
- `IsoCamera.cs`  

Você montou a cena no Unity.

## O que você fez no Unity (na ordem)

### 1. Chão

1. Hierarchy → clique direito  
2. **3D Object → Plane**  
3. (Se o chão pareceu pequeno) Inspector → **Scale** → algo como `3, 1, 3`  

### 2. Personagem provisório

1. Hierarchy → clique direito  
2. **3D Object → Cube**  
3. Subiu o cubo para não ficar enterrado: posição **Y ≈ 0.5**  
   (o Plane fica em Y = 0; o cubo padrão tem altura 1, então o centro fica em 0.5)  

### 3. Script de movimento no Cube

1. Selecionou o **Cube**  
2. Inspector → **Add Component**  
3. Digitou / escolheu **PlayerMove**  
4. (Opcional) ajustou **Speed** se quisesse mais rápido/lento  

### 4. Câmera da foto

1. Selecionou a **Main Camera**  
2. **Add Component** → **IsoCamera**  
3. No campo **Target**, arrastou o **Cube** da Hierarchy  

### 5. Teste

1. Apertou **Play** (triângulo no topo do Unity)  
2. Andou com **WASD** ou setas  
3. A câmera acompanhou  

Resultado: “meu deus… Deu certo.”

## O que esses scripts fazem (em linguagem humana)

- **PlayerMove** — a cada frame lê teclado; move o cubo no chão (X e Z); gira o cubo para a direção do movimento  
- **IsoCamera** — no `LateUpdate`, fica atrás/acima do Target e olha para ele  

## Detalhe que você perguntou depois

Cubo e Plane **não** são pai e filho. São dois objetos separados na Hierarchy.  
Eles só se encostam pela posição no mundo. Se o cubo fosse filho do Plane, andaria junto se o Plane se movesse — não é o que queremos.

## O que você aprendeu neste passo

- Hierarchy cria objetos; Inspector cola comportamento  
- Script sem estar no objeto = não roda  
- Câmera precisa saber **quem** seguir (campo Target)  

## Depois: câmera girou e o WASD “estragou”

Se você mexer na câmera (offset/ângulo), o boneco não pode mais andar só em X/Z do mundo.  
O `PlayerMove` passou a usar a **frente da câmera no chão**: W sobe na tela, A/D laterais na vista.  
