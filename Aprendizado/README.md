# Aprendizado — Unity + Eldoria 3D

Este diário conta **como você fez** cada passo, não só o que existe no projeto.
Leia na ordem. Cada arquivo descreve: o problema, o que você clicou, o que o Cursor ajudou e o resultado.

## Ordem

| # | Arquivo | O que você fez na prática |
|---|---|---|
| 00 | [00-mapa.md](00-mapa.md) | Entender pastas, janelas e para que serve cada programa |
| 01 | [01-cursor-e-unity.md](01-cursor-e-unity.md) | Instalar pacote + DotRush, escolher Cursor no Unity, abrir depurador com F5 |
| 02 | [02-primeiro-cubo.md](02-primeiro-cubo.md) | Criar Plane e Cube, colar scripts, fazer o cubo andar |
| 03 | [03-anel-verde.md](03-anel-verde.md) | Colocar SelectionRing no Cube e ajustar a altura |
| 04 | [04-vida-eldoria.md](04-vida-eldoria.md) | Criar objeto EldoriaLife e ver neblina, pinheiros e riacho |
| 05 | [05-arvores-reais.md](05-arvores-reais.md) | Baixar FBX+texturas, copiar pro Assets, ligar no Tree Prefab |
| 06 | [06-rosa-e-materiais.md](06-rosa-e-materiais.md) | Ver árvores rosa, entender o erro, testar o conserto |
| 07 | [07-casinha-e-falar.md](07-casinha-e-falar.md) | Montar casa, Prefab, apertar F — **funcionou** |
| 08 | [08-tres-casas.md](08-tres-casas.md) | Duplicar casas pelo Prefab, cada uma com um texto |
| 09 | [09-ponte.md](09-ponte.md) | Ponte + CharacterController — **cubo anda na ponte** |
| 10 | [10-capsule.md](10-capsule.md) | Trocar cubo por Capsule (personagem provisório) |

## Projeto

| Coisa | Caminho |
|---|---|
| Projeto Unity | `C:\Users\victo\Desktop\New Game Unit\New Unity Project` |
| Eldoria web (referência) | `C:\Users\victo\Desktop\Eldoria` |
| Downloads de assets | `C:\Users\victo\Desktop\Assest Novos` |
| Meta visual | Vila isométrica da foto (casas, rio, ponte, câmera alta) |

## Divisão de trabalho (como a gente tem feito)

1. No **Cursor**: escrevemos/editamos scripts `.cs` e estes MDs  
2. No **Unity**: você cria objetos, arrasta referências, aperta Play  
3. **F5** no Cursor = depurador  
4. **Play** (triângulo) no Unity = rodar o jogo  

Abra o Cursor nesta pasta: `C:\Users\victo\Desktop\New Unity Project`.

## Lógica do Eldoria (jogo web)

Não está só na memória do chat. Está em:

`ReferenciaEldoria/` — modo de jogo, sistemas, o que portar, e a Fase 6 do web.

O agente deve usar isso ao continuar o RPG (missões, combate, save, ofícios…), não só o protótipo de cubos.
