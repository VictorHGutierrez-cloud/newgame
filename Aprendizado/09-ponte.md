# 09 — Como você fez a ponte (e o que deu trabalho)

## Objetivo

Cruzar o riacho com uma ponte e o cubo andando em cima.

## O que aconteceu na prática

1. O riacho do `EldoriaLife` sumiu / Stream Center — você recriou com `SimpleStream` (`Stream_01` → Build Stream).  
2. Montou `Bridge_01` com `SimpleBridge` → Build Bridge.  
3. No começo o cubo **atravessava**: movimento antigo ignorava colisão; tábuas com fresta não ajudavam.  
4. Ajuste: ponte com **Deck** contínuo + jogador com **CharacterController**.  
5. A altura do cubo “mexia sozinha” por causa de um raycast — depois trocamos por CharacterController.  
6. No fim: **o cubo já anda na ponte**.  

## Navegação da Scene (extra deste passo)

- Pan com a bolinha fica lento com zoom perto → afasta a rodinha + **Shift**.  
- Voar: **botão direito segurado + WASD** (Scene em Perspective, não 2D).  

## O que você aprendeu

- Prop a serviço do mapa (cruzar água)  
- Collider no filho (`Deck`), não só no pai  
- `transform.position` ≠ colisão; **CharacterController** resolve andar em cima  
- Scene ≠ Game (pan/voo do Editor vs câmera do Play)  

## Câmera

Ainda pode ter detalhe chato na câmera do jogo. Fica para afinar depois — não bloqueia o próximo passo.
