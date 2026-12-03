# 04 — Como você trouxe o primeiro sopro de vida na Eldoria

## Contexto

Você: “Podemos trazer alguma vida pra Eldoria no Unity?”  
Ainda sem Blender. Combinamos clima da foto: grama, neblina, sol quente, pinheiros provisórios e um riacho de cubo azul.

O Cursor criou `Assets/Scripts/EldoriaLife.cs`.

## O que você fez no Unity

1. Hierarchy → clique direito → **Create Empty**  
2. Renomeou para `EldoriaLife`  
3. Com o objeto selecionado → **Add Component** → **EldoriaLife**  
4. (Opcional) arrastou o **Plane** no campo **Ground Renderer**  
5. **Play**  

## O que apareceu na cena

- Chão mais verde  
- Neblina no fundo  
- Sol com cara de fim de tarde  
- Pinheiros feitos de cilindros (placeholders)  
- Faixa azul de “água”  

Você confirmou: “ta funcionando.”

## Campos que você pode mexer no Inspector

| Campo | Efeito |
|---|---|
| Fog Density | Mais neblina = número maior |
| Tree Count / Pine Count | Quantas árvores |
| Area Radius | Quão longe elas nascem |
| Seed | Outra disposição (muda o número) |
| Spawn Stream | Liga/desliga o riacho |

## O que você aprendeu neste passo

- Um objeto vazio na Hierarchy pode ser só um “cérebro” com script  
- Vida de cenário no começo pode ser **placeholder** (cilindros) até entrar modelo de verdade  
- Depois disso você perguntou se podia trazer árvores reais — e o próximo passo foi exatamente isso  
