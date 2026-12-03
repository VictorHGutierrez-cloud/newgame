# 08 — Três casas pelo Prefab (cada uma fala diferente)

## Objetivo

Usar o Prefab `House_01` para popular a vila sem remontar Walls/Roof/Door.  
Cada casa tem um texto próprio no **F**.

## O que você já precisa ter

- Prefab em `Assets/Prefabs/House_01` (passo 07)  
- `PlayerInteract` no Cube  
- `Interactable` no Prefab ou na instância  

---

## O que você faz no Unity

### 1. Garantir o Interactable no Prefab

1. Project → `Assets/Prefabs` → clique em `House_01`  
2. No Inspector, veja se tem **Interactable**  
3. Se não tiver: **Add Component** → `Interactable` → isso vale para todas as cópias novas  

### 2. Limpar a cena (opcional)

Se já existe um `House_01` na Hierarchy, pode deixar. Ele conta como a casa 1.

### 3. Planta a segunda casa

1. Project → `Assets/Prefabs/House_01`  
2. Arraste para a Hierarchy (ou para a Scene)  
3. Selecione a cópia nova  
4. Inspector → **Transform → Position** → por exemplo `10, 0, 6`  
5. (Opcional) gire um pouco: **Rotation Y** = `35`  

### 4. Planta a terceira casa

1. Arraste o Prefab de novo  
2. Position por exemplo `-4, 0, 8`  
3. Rotation Y = `-20`  

Dica: não empilhe as casas uma em cima da outra. Deixe caminho para o cubo passar.

### 5. Texto diferente em cada uma

Selecione **cada instância** na Hierarchy (não o Prefab no Project) e mude só o campo **Message** do Interactable:

| Casa | Message sugerida |
|---|---|
| Casa perto do cubo | `Uma casinha quieta da Eldoria. Cheira a madeira e feno.` |
| Segunda | `Aqui mora alguém que deixa pão na janela. A porta range.` |
| Terceira | `Esta casa olha para o riacho. De noite as janelas acendem.` |

**Importante:** mude na instância da Hierarchy.  
Se mudar no Prefab em `Assets/Prefabs`, **todas** as casas novas herdam o mesmo texto.

Não precisa apertar Apply All — override por casa é o que queremos.

### 6. Testar

1. **Play**  
2. Visite as três casas  
3. Em cada uma: tip `[ F ] Falar` → **F** → texto diferente no topo  

---

## Resultado esperado

Vila com 3 casas, mesmo modelo, falas diferentes.  
Você usou Prefab de verdade, não copiou Walls na mão três vezes.

## O que você aprendeu

- Prefab = carimbo; instância = carimbo carimbado na cena  
- Override no Inspector da Hierarchy ≠ mudar o Prefab raiz  
- Interactable reutiliza o mesmo `PlayerInteract` do Cube  

## Se o tip não aparecer numa casa

1. Essa instância tem **Interactable**?  
2. **Radius** grande o bastante (tente `3` ou `4`)?  
3. Você está perto do **centro** da casa (o pivot fica no meio do chão da House)?  
4. Cube ainda tem **PlayerInteract**?

## Casas rosas no Play

**Causa:** o `Build Cottage` roda no Editor; `Shader.Find` ali falha fácil e o Prefab grava material inválido → rosa.

**Conserto:** o `SimpleCottage` agora reaplica as cores no `Awake` (quando o Play começa).  
Para o script atualizar: espera recompilar → para o Play → Play de novo.

As casas devem voltar madeira/telhado verde, sem rosa.
