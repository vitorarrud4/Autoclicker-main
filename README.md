# GsAutoClicker (Versão Própria e Auditável)

Este projeto é uma refatoração independente, leve, minimalista e **100% auditável** de um autoclicker clássico para Windows, desenvolvida em C# (Windows Forms) nativo — sem dependências externas e sem conexão com a internet.

> **Créditos e Aviso de Marca:**  
> Este projeto é uma refatoração/evolução baseada em `Autoclicker` (por `LuizSCFogaca`, link: `https://github.com/LuizSCFogaca/Autoclicker`).  
> Não possui vínculo oficial com **GS Auto Clicker** ou **OP Auto Clicker**; quaisquer marcas mencionadas pertencem aos seus respectivos proprietários.

---

## 🛡️ Por que este programa é seguro?

Softwares de autoclick baixados da internet frequentemente são distribuídos apenas como executáveis fechados, o que dificulta auditoria.

Nesta versão:
1. **Código 100% Aberto:** Todo o funcionamento do programa está em um único arquivo de texto (`GSAutoClicker.cs`) que pode ser lido em qualquer editor.
2. **Compilador Oficial do Windows:** O executável (`GSAutoClicker.exe`) pode ser gerado na sua própria máquina usando o compilador nativo do Microsoft .NET Framework (`csc.exe`).
3. **Zero Dependências de Terceiros:** Utiliza apenas chamadas oficiais do sistema operacional Windows (`user32.dll`):
   - `RegisterHotKey` / `UnregisterHotKey`: Para detectar a tecla de atalho global (ex.: `F8`) sem monitorar o restante do seu teclado.
   - `SetWindowsHookEx` / `UnhookWindowsHookEx` / `CallNextHookEx` (`WH_MOUSE_LL`): Ativado **exclusivamente durante o modo de gravação** para capturar a sequência de cliques físicos na tela, sendo desengatado logo ao encerrar.
   - `SetCursorPos`: Para mover o mouse até as coordenadas gravadas no modo de múltiplos cliques.
   - `mouse_event`: Para simular os cliques do mouse com precisão de milissegundos.

---

## ✨ Funcionalidades Desenvolvidas

### 1. Janela Principal Minimalista
- Barra compacta contendo apenas o menu superior (`Options` / `Help`) e três botões lado a lado com ícones desenhados em GDI+:
  - **Play / Stop (triângulo verde):** Inicia ou para a execução dos cliques.
  - **Gravar (círculo vermelho):** Inicia ou para a gravação contínua da sequência de cliques na tela.
  - **More:** Abre o gerenciamento de múltiplos cliques.
- Visual limpo, sem textos de resumo ou poluição na tela principal.

### 2. Opções de Clique (`Options` -> `Clicking` -> `Options...`)
- **Mouse button:** Escolha entre botão Esquerdo (`Left`), Meio (`Middle`) ou Direito (`Right`).
- **Click type:**
  - `Single`: Clique simples.
  - `Double`: Duplo clique.
  - `Mouse Down`: Mantém o botão pressionado enquanto o autoclick estiver ativo e solta ao parar.
  - `Mouse Up`: Simula apenas a soltura do botão.
- **Freeze pointer (only single click):** Trava o cursor na posição inicial enquanto os cliques únicos estão sendo executados.
- **After clicking:** Define se o programa fica aguardando (`Idle`) ou fecha automaticamente (`Quit`) após concluir uma repetição programada.

### 3. Repetição e Intervalos (`Options` -> `Clicking` -> `Repeat...`)
- **Repeat:** Escolha entre repetir um número exato de vezes (`Repeat X times`) ou clicar continuamente até você parar (`Repeat until stopped`).
- **Interval (por ciclo):** Configure em horas, minutos e segundos a pausa **após concluir cada ciclo completo** de cliques (`1, 2, 3, 4... > intervalo > 1, 2, 3, 4...`).
- **Velocidade entre cliques:** Configure em milissegundos a pausa entre pontos consecutivos dentro da mesma sequência de múltiplos cliques.

### 4. Gravação de Múltiplos Cliques (`Options` -> `Recording` -> `Multiple clicks...`)
- **Record and replay multiple clicks:** Ativa ou desativa o modo de sequência de cliques em vários lugares da tela.
- **Record all:** Grava cliques físicos em qualquer lugar da tela na ordem capturada; pressione `ESC` ou a hotkey para encerrar. Cliques na própria janela do app são ignorados.
- **Pick point:** Esconde temporariamente a janela do programa e exibe uma mira na tela para adicionar uma coordenada `(X, Y)` manualmente.
- **Remove / Clear:** Permite remover um ponto específico selecionado ou limpar toda a lista de pontos gravados.

### 5. Configurações de Atalho e Janela (`Options` -> `Settings`)
- **Hotkey (`Hotkey...`):** Clique em `Click/Stop` e pressione qualquer tecla (ou combinação com `Ctrl`, `Alt`, `Shift`) para alterar a tecla que inicia/para os cliques (padrão: `F8`).
- **View (`View...`):**
  - `Always on top`: Mantém a janela sempre visível acima de outros programas.
  - `Minimize when clicking`: Minimiza automaticamente a janela ao iniciar os cliques.

---

## 🛠️ Como Compilar Localmente

Não é necessário instalar o Visual Studio. Basta:
- Dar um duplo clique em **`compilar.bat`**, ou
- Executar no PowerShell, dentro da pasta do projeto:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /win32icon:icon.ico /out:GSAutoClicker.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll GSAutoClicker.cs