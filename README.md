# 🖨️ PClear

Ferramenta simples para Windows que resolve os problemas mais comuns de fila de impressão travada: reinicia o serviço **Spooler de Impressão** e limpa a pasta `PRINTERS`, tudo em um clique, com uma interface moderna em tema escuro.

> Feito para quem cuida de TI em escolas, escritórios e laboratórios, onde as impressoras travam com frequência e a solução quase sempre é a mesma.

---

## ✨ Funcionalidades

| Botão | O que faz |
|---|---|
| **Iniciar Correção** | Para o Spooler, limpa a fila (`C:\Windows\System32\spool\PRINTERS`) e inicia o Spooler de novo. Resolve a maioria dos casos. |
| **Reiniciar Spooler** | Apenas para e inicia o serviço, sem apagar nada. |
| **Limpar Fila** | Apaga os arquivos travados. Se algum estiver em uso, recomenda usar o *Iniciar Correção*. |
| **Verificar Serviço** | Mostra o estado do Spooler, quantos arquivos estão na fila e o estado de cada impressora. |
| **Impressoras** | Lista as impressoras físicas e seu estado: ociosa (disponível), imprimindo, com erro ou não disponível (offline). |
| **Chamar Suporte** | Abre uma janela com o QR code de contato do suporte (WhatsApp). |

---

## 📋 Requisitos

- Windows 10 ou 11 (o .NET Framework 4 já vem instalado).
- Permissão de **Administrador** (o programa pede sozinho ao abrir, pois o Windows exige isso para parar o Spooler).

Não é necessário instalar nada para compilar: o compilador (`csc.exe`) já faz parte do Windows.

---

## 🔨 Como compilar

1. Baixe ou clone este repositório e deixe todos os arquivos na mesma pasta.
2. (Opcional) Adicione suas imagens personalizadas, veja a seção abaixo.
3. Dê dois cliques em **`compilar.bat`**.
4. O arquivo **`PClear.exe`** será criado na mesma pasta.

As imagens são embutidas dentro do `.exe`, então para usar nas outras máquinas basta copiar só o executável (por pendrive ou pasta compartilhada).

Se a compilação falhar, o `compilar.bat` mostra a mensagem de erro na tela. Abra uma *issue* com ela e ajudamos.

---

## 🎨 Personalização

Coloque estes arquivos **na mesma pasta do `compilar.bat`**, com exatamente estes nomes, e compile de novo:

| Arquivo | Para que serve | Observação |
|---|---|---|
| `qr.png` | QR code do botão **Chamar Suporte** | Veja o passo a passo abaixo |
| `logo.png` | Imagem exibida no rodapé da tela principal | Quadrada, PNG, de preferência com fundo transparente |
| `icone.ico` | Ícone do `.exe`, da janela e da barra de tarefas | Precisa ser `.ico` (com vários tamanhos: 16, 32, 48 e 256 px) |

Todos são opcionais. Se algum não existir, o `compilar.bat` avisa e o programa funciona normalmente sem ele (no caso do QR, a janela de suporte mostra uma mensagem pedindo para adicioná-lo).

### 📱 Como colocar o QR code do seu suporte

Você precisa de um QR code que leve até o seu contato de suporte. O mais comum é o link direto do WhatsApp:

1. Monte o link no formato `https://wa.me/55DDDNUMERO`, com código do país, DDD e número, **só dígitos**.
   Exemplo: `https://wa.me/5535999999999`
   *(Opcional: acrescente uma mensagem inicial com `?text=`, por exemplo `https://wa.me/5535999999999?text=Preciso%20de%20ajuda%20com%20a%20impressora`)*
2. Abra qualquer gerador de QR code gratuito (por exemplo, qr-code-generator.com ou qrcode-monkey.com) e cole o link.
3. Baixe a imagem em **PNG**.
4. Renomeie o arquivo para **`qr.png`** e coloque na pasta do projeto.
5. Rode o **`compilar.bat`** de novo.
6. Abra o programa, clique em **Chamar Suporte** e teste escaneando com o celular.

> 💡 O WhatsApp também gera um QR code do seu perfil (em *Configurações*, toque no ícone de QR ao lado do seu nome), mas o link `wa.me` costuma ser mais prático, porque abre direto a conversa.
>
> O QR não precisa ser do WhatsApp: pode apontar para um e-mail, formulário, site de chamados ou qualquer outro canal. Basta gerar o QR do endereço desejado.

> ⚠️ **Privacidade:** se o repositório for público, o `qr.png` (e o número dentro dele) ficará visível para todos. Se não quiser isso, não envie o `qr.png` ao GitHub (adicione-o a um arquivo `.gitignore`) ou deixe o repositório privado.

### ✏️ Alterar os créditos e textos

Abra o `PClear.cs` em qualquer editor de texto e procure por:

- `GithubUrl`: endereço do GitHub usado no link do rodapé.
- `link.Text`: texto exibido no rodapé (nome e link).
- `ShowSupport()`: janela do **Chamar Suporte** (título e texto abaixo do QR).

Depois de editar, rode o `compilar.bat` novamente.

---

## ▶️ Como usar

1. Execute o `PClear.exe` (aceite o pedido de Administrador).
2. Em caso de impressão travada, clique em **Iniciar Correção**.
3. Acompanhe o resultado no painel de mensagens.
4. Se ainda não resolver, use **Verificar Serviço** / **Impressoras** para ver se há alguma impressora com erro ou offline, e **Chamar Suporte** para pedir ajuda.

> Para impressoras compartilhadas em rede, rode o programa no **computador que serve de servidor de impressão**, e não no que apenas envia o documento.

---

## ⚙️ Como funciona

- O Spooler é parado com `net stop spooler /y`. Se ele não responder em 15 segundos, o processo `spoolsv.exe` é encerrado à força.
- Os arquivos de `C:\Windows\System32\spool\PRINTERS` são apagados (os trabalhos de impressão presos).
- O serviço é iniciado novamente e o resultado é mostrado na tela.
- O estado das impressoras vem do WMI (`Win32_Printer`). Impressoras virtuais (PDF, XPS, OneNote, Fax) são ocultadas da lista.

> ⚠️ Os trabalhos que estavam na fila de impressão são **apagados** e precisam ser enviados de novo.

---

## 📁 Estrutura do projeto

```
PClear/
├── PClear.cs   # código-fonte (C# / Windows Forms)
├── admin.manifest        # solicita permissão de Administrador
├── compilar.bat          # gera o PClear.exe
├── qr.png                # (opcional) QR code do suporte
├── logo.png              # (opcional) imagem do rodapé
└── icone.ico             # (opcional) ícone do programa
```

---

## 👤 Créditos

Desenvolvido por **[Xnatani](https://github.com/Xnatani)**.

## 📄 Licença

Defina aqui a licença do projeto (por exemplo, [MIT](https://choosealicense.com/licenses/mit/)).
