# 01 — Como você ligou o Cursor ao Unity

## Contexto

Você queria criar o jogo **junto** com o Cursor: eu escrevo C#, você testa no Unity.  
O Unity 6 já estava instalado (`6000.6.9f1`). O projeto aberto era `New Unity Project`.  
O Eldoria no navegador continuava existindo, mas o 3D nasceu neste projeto Unity.

Seguimos um guia do Reddit ([Cursor + Unity](https://www.reddit.com/r/Unity3D/)) e o pacote [com.unity.ide.cursor](https://github.com/boxqkrtm/com.unity.ide.cursor.git).

## Passo a passo do que aconteceu

### 1. Pacote Cursor Editor no Unity

O Cursor adicionou no `Packages/manifest.json` a linha:

`com.boxqkrtm.ide.cursor` → `https://github.com/boxqkrtm/com.unity.ide.cursor.git`

(O comentário do Reddit avisou: a URL precisa terminar em `.git` no Windows.)

O Unity, que já estava aberto, baixou sozinho. No Project → Packages apareceu **Cursor Editor**.

### 2. Você escolheu o Cursor como editor

No Unity:

1. **Edit → Preferences** (ou **Edit → Project Settings** / aba Preferences, conforme a janela)  
2. **External Tools**  
3. **External Script Editor** → **Cursor**  

Você confirmou: “Já escolhi o cursor!!”

### 3. Extensão DotRush no Cursor

Você pediu para instalar o [DotRush](https://github.com/JaneySprings/DotRush).  
O Cursor instalou: `nromanov.dotrush` (versão que saiu na hora: 26.11.307).

Isso dá IntelliSense C# e o depurador **Unity Debugger**.

### 4. Pasta `.vscode` (a parte que quase quebrou)

O pacote do Unity tinha gerado um `launch.json` com:

- nome: `Attach to Unity`  
- type: `vstuc` ← isso é Visual Studio Tools, **não** DotRush  

O guia e o autor do DotRush dizem para usar:

```json
{
  "name": "Unity Debugger",
  "type": "unity",
  "request": "attach"
}
```

Nós trocamos o arquivo, recomendamos DotRush no `extensions.json`, e no `settings.json` escondemos Library/Temp/Logs na busca.  
Também listamos as DLLs `Assembly-CSharp` para o passo a passo do depurador não pular linha.

### 5. Seu primeiro F5

No começo o F5 “não funcionava” porque o Cursor estava na pasta **Eldoria** (jogo web), não no projeto Unity.

O que você fez de certo depois:

1. Abriu a pasta `New Unity Project` no Cursor  
2. Deixou o Unity aberto  
3. Apertou **F5** no Cursor (não no Unity)  
4. Escolheu **Unity Debugger**  

No log apareceu um monte de `Loaded assembly: ... System.dll [External]`.  
Isso significa: **deu certo** — o depurador grudou no processo do Unity. Aquelas linhas não são o seu jogo; são bibliotecas internas.

## O que você aprendeu neste passo

- F5 = Cursor. Play = Unity.  
- Pasta aberta no Cursor tem que ser o projeto Unity.  
- Se o `launch.json` voltar com `vstuc`, apaga e deixa só `type: "unity"`.  
