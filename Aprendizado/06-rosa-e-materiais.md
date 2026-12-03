# 06 — Como você passou do bege/rosa para textura certa

## Contexto (duas falhas, um acerto)

### Tentativa 1 — folhas claras

As árvores nasceram, mas sem material bom. Pareciam madeira/folha bege.  
Pedimos materiais prontos aplicados automático.

### Tentativa 2 — tudo rosa

O Cursor criou arquivos `.mat` na mão (YAML) em `Assets/Models/Trees/Materials/`:

- TreeLeaf, TreeBark, TreeBranch  

Você apertou Play → **ficou tudo rosa**.

No Unity, **rosa/magenta = material sem shader válido**.  
Os `.mat` inventados não bateram com o que o Unity 6 Built-in esperava.

## O que o Cursor fez para consertar

1. Apagou os `.mat` quebrados  
2. Reescreveu o `EldoriaLife` para, no **Play**:  
   - ler `Leaf.png`, `Bark.png`, `Branch.png` (e normals)  
   - criar `Material` com `Shader.Find("Standard")`  
   - aplicar folha/tronco/galho em cada árvore spawnada  
3. Ajustou import das texturas (alpha nas folhas; normals como Normal Map)  

## O que você fez

1. Esperou o script recompilar  
2. Parou o Play se estava rodando  
3. Apertou **Play** de novo  
4. Confirmou: “deu certo te amo!!”  

## Checklist se um dia voltar o rosa

1. **Apply Tree Materials** ligado no `EldoriaLife`?  
2. Existem `Assets/Models/Trees/Textures/Leaf.png` e `Bark.png`?  
3. Console mostra aviso “não achou Leaf.png”?  
4. Não arraste `.mat` rosa feitos à mão para o modelo  

## O que você aprendeu neste passo

| Peça | Função |
|---|---|
| FBX | Formato da árvore |
| PNG/JPG | Cor e detalhes |
| Material | Shader + texturas aplicados no Renderer |
| Rosa | Shader/material inválido |

Preferência neste projeto: material montado **no código no Play**, não YAML de material escrito à mão.

## Mesmo rosa nas casas (passo 08)

As casinhas do Prefab também ficaram rosa: o `Build Cottage` cria material no Editor, e o shader não grava bem no Prefab.  
O `SimpleCottage` passou a pintar de novo no `Awake` do Play — mesma lição das árvores.
