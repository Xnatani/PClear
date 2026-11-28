using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Management;
using System.Reflection;
using System.ServiceProcess;
using System.Threading;
using System.Windows.Forms;

namespace LimpaImpressoras
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    class MainForm : Form
    {
        // Paleta
        static readonly Color Bg = Color.FromArgb(18, 20, 26);
        static readonly Color Card = Color.FromArgb(28, 31, 40);
        static readonly Color Card2 = Color.FromArgb(40, 44, 56);
        static readonly Color TextC = Color.FromArgb(232, 234, 240);
        static readonly Color Muted = Color.FromArgb(139, 144, 160);
        static readonly Color Accent = Color.FromArgb(59, 130, 246);
        static readonly Color Success = Color.FromArgb(52, 211, 153);
        static readonly Color Warn = Color.FromArgb(251, 191, 36);
        static readonly Color Error = Color.FromArgb(248, 113, 113);

        const string GithubUrl = "https://github.com/Xnatani";

        Button btnFix, btnRestart, btnClear, btnCheck, btnPrinters, btnSupport;
        RichTextBox log;
        bool busy;
        System.Windows.Forms.Timer flashTimer;
        int flashCount;

        public MainForm()
        {
            Text = "Manutenção de Impressoras";
            ClientSize = new Size(560, 710);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Bg;
            ForeColor = TextC;
            Font = new Font("Segoe UI", 10f);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Label title = new Label();
            title.Text = "Manutenção de Impressoras";
            title.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
            title.ForeColor = TextC;
            title.AutoSize = true;
            title.Location = new Point(28, 20);
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = "Resolve travamentos na fila de impressão";
            sub.ForeColor = Muted;
            sub.AutoSize = true;
            sub.Location = new Point(32, 62);
            Controls.Add(sub);

            btnFix = MakeButton("Iniciar Correção", 32, 100, 496, 64, Accent);
            btnFix.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            btnRestart = MakeButton("Reiniciar Spooler", 32, 180, 242, 48, Card2);
            btnClear = MakeButton("Limpar Fila", 286, 180, 242, 48, Card2);
            btnCheck = MakeButton("Verificar Serviço", 32, 240, 242, 48, Card2);
            btnPrinters = MakeButton("Impressoras", 286, 240, 242, 48, Card2);
            btnSupport = MakeButton("Chamar Suporte", 32, 300, 496, 48, Card2);

            btnFix.Click += delegate { RunTask("Iniciar Correção", DoFix); };
            btnRestart.Click += delegate { RunTask("Reiniciar Spooler", DoRestart); };
            btnClear.Click += delegate { RunTask("Limpar Fila", DoClear); };
            btnCheck.Click += delegate { RunTask("Verificar Serviço", DoCheck); };
            btnPrinters.Click += delegate { RunTask("Impressoras", DoPrinters); };
            btnSupport.Click += delegate { ShowSupport(); };

            log = new RichTextBox();
            log.SetBounds(32, 368, 496, 230);
            log.ReadOnly = true;
            log.BorderStyle = BorderStyle.None;
            log.BackColor = Card;
            log.ForeColor = TextC;
            log.Font = new Font("Consolas", 9.5f);
            log.DetectUrls = false;
            Controls.Add(log);

            // Rodapé com créditos
            Image logo = LoadResourceImage("logo.png");
            int cx = 32;
            if (logo != null)
            {
                PictureBox pb = new PictureBox();
                pb.SetBounds(32, 616, 64, 64);
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.Image = logo;
                pb.BackColor = Bg;
                Controls.Add(pb);
                cx = 108;
            }

            Label by = new Label();
            by.Text = "Desenvolvido por";
            by.ForeColor = Muted;
            by.AutoSize = true;
            by.Location = new Point(cx, 628);
            Controls.Add(by);

            LinkLabel link = new LinkLabel();
            link.Text = "Xnatani  •  github.com/Xnatani";
            link.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            link.LinkColor = Color.FromArgb(96, 165, 250);
            link.ActiveLinkColor = Color.White;
            link.VisitedLinkColor = Color.FromArgb(96, 165, 250);
            link.LinkBehavior = LinkBehavior.HoverUnderline;
            link.AutoSize = true;
            link.Location = new Point(cx, 650);
            link.LinkClicked += delegate
            {
                try { Process.Start(GithubUrl); } catch { }
            };
            Controls.Add(link);

            flashTimer = new System.Windows.Forms.Timer();
            flashTimer.Interval = 400;
            flashTimer.Tick += delegate
            {
                flashCount++;
                if (flashCount >= 8)
                {
                    flashTimer.Stop();
                    btnFix.BackColor = Accent;
                    btnFix.ForeColor = Color.White;
                    return;
                }
                bool on = (flashCount % 2 == 1);
                btnFix.BackColor = on ? Warn : Accent;
                btnFix.ForeColor = on ? Color.Black : Color.White;
            };

            Log("Pronto. Escolha uma ação acima.", Muted);
        }

        // ---------- Interface ----------

        Button MakeButton(string text, int x, int y, int w, int h, Color back)
        {
            Button b = new Button();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Lighten(back);
            b.FlatAppearance.MouseDownBackColor = back;
            b.UseVisualStyleBackColor = false;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            Round(b, 12);
            Controls.Add(b);
            return b;
        }

        static Color Lighten(Color c)
        {
            return Color.FromArgb(Math.Min(255, c.R + 22), Math.Min(255, c.G + 22), Math.Min(255, c.B + 22));
        }

        static void Round(Control c, int r)
        {
            GraphicsPath gp = new GraphicsPath();
            int d = r * 2;
            gp.AddArc(0, 0, d, d, 180, 90);
            gp.AddArc(c.Width - d, 0, d, d, 270, 90);
            gp.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            gp.AddArc(0, c.Height - d, d, d, 90, 90);
            gp.CloseFigure();
            c.Region = new Region(gp);
        }

        static Image LoadResourceImage(string name)
        {
            try
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
                {
                    if (s == null) return null;
                    using (Image img = Image.FromStream(s))
                    {
                        return new Bitmap(img);
                    }
                }
            }
            catch { return null; }
        }

        void Log(string text, Color color)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(delegate { Log(text, color); }));
                return;
            }
            log.SelectionStart = log.TextLength;
            log.SelectionLength = 0;
            log.SelectionColor = color;
            log.AppendText(text + "\n");
            log.SelectionColor = log.ForeColor;
            log.ScrollToCaret();
        }

        void SetButtons(bool enabled)
        {
            btnFix.Enabled = enabled;
            btnRestart.Enabled = enabled;
            btnClear.Enabled = enabled;
            btnCheck.Enabled = enabled;
            btnPrinters.Enabled = enabled;
        }

        void Flash()
        {
            BeginInvoke(new Action(delegate
            {
                flashCount = 0;
                flashTimer.Start();
            }));
        }

        void RunTask(string title, Action work)
        {
            if (busy) return;
            busy = true;
            SetButtons(false);
            Log("", Muted);
            Log("=== " + title + " ===", Accent);

            Thread t = new Thread(delegate()
            {
                try { work(); }
                catch (Exception ex)
                {
                    Log("Erro: " + ex.Message, Error);
                    Log("Confira se o programa está rodando como Administrador.", Warn);
                }
                finally
                {
                    try
                    {
                        if (!IsDisposed)
                            BeginInvoke(new Action(delegate { busy = false; SetButtons(true); }));
                    }
                    catch { }
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        void ShowSupport()
        {
            Form f = new Form();
            f.Text = "Chamar Suporte";
            f.ClientSize = new Size(380, 460);
            f.StartPosition = FormStartPosition.CenterParent;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ShowInTaskbar = false;
            f.BackColor = Bg;
            f.ForeColor = TextC;
            f.Font = new Font("Segoe UI", 10f);

            Label t = new Label();
            t.Text = "Chamar Suporte";
            t.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            t.AutoSize = true;
            t.Location = new Point(24, 20);
            f.Controls.Add(t);

            Image qr = LoadResourceImage("qr.png");
            if (qr != null)
            {
                PictureBox pb = new PictureBox();
                pb.SetBounds(50, 70, 280, 280);
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.BackColor = Color.White;
                pb.Image = qr;
                f.Controls.Add(pb);

                Label l = new Label();
                l.Text = "Escaneie o QR code com a câmera\nou pelo WhatsApp para falar com o suporte.";
                l.ForeColor = Muted;
                l.TextAlign = ContentAlignment.TopCenter;
                l.SetBounds(20, 366, 340, 60);
                f.Controls.Add(l);
            }
            else
            {
                Label l = new Label();
                l.Text = "QR code não encontrado.\n\nColoque o arquivo qr.png na pasta do programa e rode o compilar.bat de novo.";
                l.ForeColor = Warn;
                l.SetBounds(30, 90, 320, 200);
                f.Controls.Add(l);
            }

            f.ShowDialog(this);
            f.Dispose();
        }

        // ---------- Ações ----------

        void DoFix()
        {
            Log("[1/3] Parando o Spooler de Impressão...", Muted);
            StopSpooler();
            Log("[2/3] Limpando a fila (pasta PRINTERS)...", Muted);
            int fails = ClearQueue();
            Log("[3/3] Iniciando o Spooler de Impressão...", Muted);
            StartSpooler();

            if (fails > 0)
            {
                Log("Concluído, mas " + fails + " arquivo(s) não puderam ser apagados.", Warn);
                Log("Reinicie o computador e tente novamente.", Warn);
            }
            else
            {
                Log("Correção concluída! Tente imprimir novamente.", Success);
            }
        }

        void DoRestart()
        {
            Log("Parando o Spooler...", Muted);
            StopSpooler();
            Log("Iniciando o Spooler...", Muted);
            StartSpooler();
            Log("Spooler reiniciado.", Success);
        }

        void DoClear()
        {
            int fails = ClearQueue();
            if (fails > 0)
            {
                Log("A fila NÃO foi totalmente limpa (arquivos em uso).", Warn);
                Log("Recomendação: use o botão \"Iniciar Correção\".", Warn);
                Flash();
            }
            else
            {
                Log("Fila limpa.", Success);
            }
        }

        void DoCheck()
        {
            ServiceControllerStatus st = GetSpoolerStatus();
            Log("Spooler de Impressão: " + Translate(st),
                st == ServiceControllerStatus.Running ? Success : Error);

            int pend = CountQueueFiles();
            if (pend > 0)
                Log("Arquivos na fila (PRINTERS): " + pend, Warn);
            else
                Log("Arquivos na fila (PRINTERS): 0", Muted);

            if (st != ServiceControllerStatus.Running)
            {
                Log("Recomendação: use \"Reiniciar Spooler\" ou \"Iniciar Correção\".", Warn);
                Flash();
                return;
            }
            Log("", Muted);
            ListPrinters();
        }

        void DoPrinters()
        {
            if (GetSpoolerStatus() != ServiceControllerStatus.Running)
            {
                Log("O Spooler não está em execução, então as impressoras não podem ser consultadas.", Error);
                Log("Recomendação: use \"Iniciar Correção\".", Warn);
                Flash();
                return;
            }
            ListPrinters();
        }

        // ---------- Funções de apoio ----------

        static string Translate(ServiceControllerStatus s)
        {
            switch (s)
            {
                case ServiceControllerStatus.Running: return "Em execução";
                case ServiceControllerStatus.Stopped: return "Parado";
                case ServiceControllerStatus.StartPending: return "Iniciando...";
                case ServiceControllerStatus.StopPending: return "Parando...";
                case ServiceControllerStatus.Paused: return "Pausado";
                default: return s.ToString();
            }
        }

        static ServiceControllerStatus GetSpoolerStatus()
        {
            using (ServiceController sc = new ServiceController("Spooler"))
            {
                return sc.Status;
            }
        }

        static string QueueFolder()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"System32\spool\PRINTERS");
        }

        static int CountQueueFiles()
        {
            try
            {
                string dir = QueueFolder();
                return Directory.Exists(dir) ? Directory.GetFiles(dir).Length : 0;
            }
            catch { return 0; }
        }

        static void RunProcess(string exe, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo(exe, args);
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            psi.WindowStyle = ProcessWindowStyle.Hidden;
            using (Process p = Process.Start(psi))
            {
                p.WaitForExit(20000);
            }
        }

        void StopSpooler()
        {
            using (ServiceController sc = new ServiceController("Spooler"))
            {
                if (sc.Status == ServiceControllerStatus.Stopped)
                {
                    Log("   Spooler já estava parado.", Muted);
                    return;
                }
                RunProcess("net", "stop spooler /y");
                sc.Refresh();
                try
                {
                    sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(15));
                }
                catch (System.ServiceProcess.TimeoutException)
                {
                    Log("   O serviço não respondeu. Encerrando spoolsv.exe à força...", Warn);
                    foreach (Process p in Process.GetProcessesByName("spoolsv"))
                    {
                        try { p.Kill(); } catch { }
                    }
                    Thread.Sleep(1500);
                }
            }
        }

        void StartSpooler()
        {
            using (ServiceController sc = new ServiceController("Spooler"))
            {
                sc.Refresh();
                if (sc.Status == ServiceControllerStatus.Running) return;
                if (sc.Status == ServiceControllerStatus.Stopped) sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
            }
        }

        int ClearQueue()
        {
            string dir = QueueFolder();
            if (!Directory.Exists(dir))
            {
                Log("   Pasta PRINTERS não encontrada.", Warn);
                return 0;
            }
            string[] files = Directory.GetFiles(dir);
            if (files.Length == 0)
            {
                Log("   A fila já está vazia.", Muted);
                return 0;
            }
            int ok = 0, fail = 0;
            foreach (string f in files)
            {
                try { File.Delete(f); ok++; }
                catch { fail++; }
            }
            Log("   Apagados: " + ok + "  |  Em uso/falha: " + fail, fail > 0 ? Warn : Muted);
            return fail;
        }

        static readonly string[] Virtuais = { "Microsoft Print to PDF", "Microsoft XPS", "OneNote", "Fax" };

        static bool EhVirtual(string nome)
        {
            foreach (string v in Virtuais)
                if (nome.IndexOf(v, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        static string Describe(ManagementBaseObject p, out Color color)
        {
            uint status = p["PrinterStatus"] != null ? Convert.ToUInt32(p["PrinterStatus"]) : 2;
            bool offline = p["WorkOffline"] != null && Convert.ToBoolean(p["WorkOffline"]);
            uint err = p["DetectedErrorState"] != null ? Convert.ToUInt32(p["DetectedErrorState"]) : 0;

            if (offline || err == 9 || status == 7)
            {
                color = Warn;
                return "Não disponível (offline)";
            }

            string erro = null;
            switch (err)
            {
                case 4: erro = "sem papel"; break;
                case 6: erro = "sem toner"; break;
                case 7: erro = "tampa aberta"; break;
                case 8: erro = "papel atolado"; break;
                case 10: erro = "requer manutenção"; break;
                case 11: erro = "bandeja de saída cheia"; break;
            }
            if (erro != null)
            {
                color = Error;
                return "Com erro: " + erro;
            }
            if (status == 6)
            {
                color = Error;
                return "Com erro (impressão parada)";
            }

            color = Success;
            string aviso = "";
            if (err == 3) aviso = " - aviso: pouco papel";
            else if (err == 5) aviso = " - aviso: pouco toner";

            switch (status)
            {
                case 3: return "Ociosa (disponível)" + aviso;
                case 4: color = Accent; return "Imprimindo" + aviso;
                case 5: color = Accent; return "Aquecendo" + aviso;
                default: color = Muted; return "Estado desconhecido";
            }
        }

        void ListPrinters()
        {
            Log("Impressoras:", TextC);
            int n = 0;
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM Win32_Printer"))
                {
                    foreach (ManagementBaseObject p in s.Get())
                    {
                        string nome = Convert.ToString(p["Name"]);
                        if (EhVirtual(nome)) continue;
                        Color c;
                        string estado = Describe(p, out c);
                        Log("  - " + nome, TextC);
                        Log("      " + estado, c);
                        n++;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("   Não foi possível consultar as impressoras: " + ex.Message, Error);
                return;
            }
            if (n == 0) Log("   Nenhuma impressora física encontrada.", Warn);
        }
    }
}
