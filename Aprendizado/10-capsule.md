# 10 — Cubo → Capsule (personagem provisório)

## Objetivo

Trocar o cubo por um **Capsule**: ainda é placeholder, mas já parece “boneco” (cabeça/corpo).  
Manter movimento, anel verde, F para falar e CharacterController.

## O que você faz no Unity

### 1. Criar o Capsule

1. Hierarchy → clique direito → **3D Object → Capsule**  
2. Nome: `Player` (ou `Arthos`)  
3. Position: copie a do Cube (mesmo X/Z; Y ≈ `1` porque o capsule padrão tem altura 2 e o centro fica no meio)  

Dica: selecione o Cube, anote Position; no Capsule cole os mesmos X e Z. Y comece em `1`.

### 2. Passar os scripts do Cube para o Capsule

No **Cube**, você tem (ou tinha):

- `PlayerMove`  
- `SelectionRing`  
- `PlayerInteract`  

No **Capsule**:

1. **Add Component** → `PlayerMove`  
2. **Add Component** → `SelectionRing`  
3. **Add Component** → `PlayerInteract`  

No `PlayerMove` do Capsule:

- **Height** = `2` (capsule padrão)  
- Se existir campo de CharacterController na cena depois do Play, o script cria sozinho; centro típico Y = `1`, height `2`, radius `0.4`

### 3. Câmera seguir o Capsule

1. Selecione **Main Camera**  
2. No `IsoCamera` → **Target** → arraste o **Capsule** (não o Cube)  

### 4. Ajustar o anel

1. No Capsule → `SelectionRing`  
2. Ajuste **Height Offset** / **Radius** até o círculo ficar no chão sob os “pés”  

### 5. Desligar ou apagar o Cube

1. Selecione o Cube antigo  
2. Desmarque o checkbox no topo do Inspector (desativa) **ou** Delete  
3. Não deixe dois `PlayerInteract` ativos (Cube + Capsule) senão o F confunde  

### 6. Testar

1. **Play**  
2. WASD — anda como antes (relativo à câmera)  
3. Sobe na ponte  
4. Chega numa casa → **F**  
5. Anel verde visível sob o capsule  

---

## CharacterController no Capsule

O `PlayerMove` no `Awake` adiciona CharacterController se faltar e desliga BoxCollider.

Para o Capsule, se a altura ficar estranha, no Play pause e no CharacterController confira:

| Campo | Valor sugerido |
|---|---|
| Height | 2 |
| Radius | 0.4 |
| Center Y | 1 |
| Step Offset | 0.4 |

(Esses valores o script já tenta pôr para o cubo; se o capsule “afundar”, me avisa que ajustamos o script para detectar capsule.)

---

## O que você aprende neste passo

- Placeholder melhor sem modelar personagem  
- Migrar componentes de um objeto para outro  
- Target da câmera tem que apontar para o jogador atual  
- Um só “jogador” ativo na cena  

## Quando terminar

Me avisa se andou / ponte / F / anel ok. Aí documentamos o resultado e vamos ao **11** (NPC parado).
