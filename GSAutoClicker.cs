using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace GSAutoClickerClone
{
    public enum MouseButtonType
    {
        Left,
        Middle,
        Right
    }

    public enum ClickActionType
    {
        Single,
        Double,
        MouseDown,
        MouseUp
    }

    public enum AfterClickAction
    {
        Idle,
        Quit
    }

    public class ClickSettings
    {
        // Clicking -> Options
        public MouseButtonType MouseButton = MouseButtonType.Left;
        public ClickActionType ClickType = ClickActionType.Single;
        public bool FreezePointer = false;
        public AfterClickAction AfterClick = AfterClickAction.Idle;

        // Clicking -> Repeat
        public int Hours = 0;
        public int Minutes = 0;
        public int Seconds = 0;
        public int Milliseconds = 100;
        public int RandomOffsetMs = 0;
        public bool RepeatUntilStopped = true;
        public int RepeatCount = 10;

        // Clicking -> Repeat -> Cycle interval
        public bool EnableCycleInterval = false;
        public int CycleIntervalHours = 0;
        public int CycleIntervalMinutes = 0;
        public int CycleIntervalSeconds = 0;
        public int CycleIntervalMilliseconds = 0;

        // Recording -> Multiple Clicks
        public bool EnableMultipleClicks = false;
        public List<Point> RecordedPoints = new List<Point>();

        // Settings -> Hotkey
        public Keys Hotkey = Keys.F8;
        public uint HotkeyModifiers = 0; // MOD_NONE = 0, MOD_ALT = 1, MOD_CONTROL = 2, MOD_SHIFT = 4

        // Settings -> View
        public bool AlwaysOnTop = true;
        public bool HideWhenClicking = false;

        private static string GetSettingsFilePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini");
        }

        public void Save()
        {
            try
            {
                List<string> lines = new List<string>();
                lines.Add("Hours=" + Hours);
                lines.Add("Minutes=" + Minutes);
                lines.Add("Seconds=" + Seconds);
                lines.Add("Milliseconds=" + Milliseconds);
                lines.Add("RandomOffsetMs=" + RandomOffsetMs);
                lines.Add("RepeatUntilStopped=" + RepeatUntilStopped);
                lines.Add("RepeatCount=" + RepeatCount);
                lines.Add("EnableCycleInterval=" + EnableCycleInterval);
                lines.Add("CycleIntervalHours=" + CycleIntervalHours);
                lines.Add("CycleIntervalMinutes=" + CycleIntervalMinutes);
                lines.Add("CycleIntervalSeconds=" + CycleIntervalSeconds);
                lines.Add("CycleIntervalMilliseconds=" + CycleIntervalMilliseconds);
                lines.Add("MouseButton=" + (int)MouseButton);
                lines.Add("ClickType=" + (int)ClickType);
                lines.Add("FreezePointer=" + FreezePointer);
                lines.Add("AfterClick=" + (int)AfterClick);
                lines.Add("EnableMultipleClicks=" + EnableMultipleClicks);
                lines.Add("Hotkey=" + (int)Hotkey);
                lines.Add("HotkeyModifiers=" + HotkeyModifiers);
                lines.Add("AlwaysOnTop=" + AlwaysOnTop);
                lines.Add("HideWhenClicking=" + HideWhenClicking);

                List<string> pts = new List<string>();
                for (int i = 0; i < RecordedPoints.Count; i++)
                {
                    pts.Add(RecordedPoints[i].X + "," + RecordedPoints[i].Y);
                }
                lines.Add("RecordedPoints=" + string.Join(";", pts.ToArray()));

                File.WriteAllLines(GetSettingsFilePath(), lines.ToArray());
            }
            catch
            {
                // Ignora erros de permissão de escrita caso executado em pasta somente leitura
            }
        }

        public void Load()
        {
            try
            {
                string path = GetSettingsFilePath();
                if (!File.Exists(path)) return;

                string[] lines = File.ReadAllLines(path);
                foreach (string rawLine in lines)
                {
                    if (string.IsNullOrWhiteSpace(rawLine)) continue;
                    int eq = rawLine.IndexOf('=');
                    if (eq <= 0) continue;

                    string key = rawLine.Substring(0, eq).Trim();
                    string val = rawLine.Substring(eq + 1).Trim();

                    int intVal;
                    bool boolVal;
                    uint uintVal;

                    switch (key)
                    {
                        case "Hours":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 999) Hours = intVal;
                            break;
                        case "Minutes":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 59) Minutes = intVal;
                            break;
                        case "Seconds":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 59) Seconds = intVal;
                            break;
                        case "Milliseconds":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 999) Milliseconds = intVal;
                            break;
                        case "RandomOffsetMs":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 60000) RandomOffsetMs = intVal;
                            break;
                        case "RepeatUntilStopped":
                            if (bool.TryParse(val, out boolVal)) RepeatUntilStopped = boolVal;
                            break;
                        case "RepeatCount":
                            if (int.TryParse(val, out intVal) && intVal >= 1 && intVal <= 1000000) RepeatCount = intVal;
                            break;
                        case "EnableCycleInterval":
                            if (bool.TryParse(val, out boolVal)) EnableCycleInterval = boolVal;
                            break;
                        case "CycleIntervalHours":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 999) CycleIntervalHours = intVal;
                            break;
                        case "CycleIntervalMinutes":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 59) CycleIntervalMinutes = intVal;
                            break;
                        case "CycleIntervalSeconds":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 59) CycleIntervalSeconds = intVal;
                            break;
                        case "CycleIntervalMilliseconds":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 999) CycleIntervalMilliseconds = intVal;
                            break;
                        case "MouseButton":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 2) MouseButton = (MouseButtonType)intVal;
                            break;
                        case "ClickType":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 3) ClickType = (ClickActionType)intVal;
                            break;
                        case "FreezePointer":
                            if (bool.TryParse(val, out boolVal)) FreezePointer = boolVal;
                            break;
                        case "AfterClick":
                            if (int.TryParse(val, out intVal) && intVal >= 0 && intVal <= 1) AfterClick = (AfterClickAction)intVal;
                            break;
                        case "EnableMultipleClicks":
                            if (bool.TryParse(val, out boolVal)) EnableMultipleClicks = boolVal;
                            break;
                        case "Hotkey":
                            if (int.TryParse(val, out intVal) && intVal > 0) Hotkey = (Keys)intVal;
                            break;
                        case "HotkeyModifiers":
                            if (uint.TryParse(val, out uintVal)) HotkeyModifiers = uintVal;
                            break;
                        case "AlwaysOnTop":
                            if (bool.TryParse(val, out boolVal)) AlwaysOnTop = boolVal;
                            break;
                        case "HideWhenClicking":
                            if (bool.TryParse(val, out boolVal)) HideWhenClicking = boolVal;
                            break;
                        case "RecordedPoints":
                            RecordedPoints.Clear();
                            if (!string.IsNullOrEmpty(val))
                            {
                                string[] items = val.Split(';');
                                foreach (string item in items)
                                {
                                    string[] coords = item.Split(',');
                                    int px, py;
                                    if (coords.Length == 2 && int.TryParse(coords[0], out px) && int.TryParse(coords[1], out py))
                                    {
                                        RecordedPoints.Add(new Point(px, py));
                                    }
                                }
                            }
                            break;
                    }
                }
            }
            catch
            {
                // Se o arquivo estiver corrompido, mantém os padrões
            }
        }

        public int GetTotalIntervalMs()
        {
            long total = (long)Hours * 3600000L
                       + (long)Minutes * 60000L
                       + (long)Seconds * 1000L
                       + (long)Milliseconds;
            if (total < 1) total = 1;
            if (total > int.MaxValue) total = int.MaxValue;
            return (int)total;
        }

        public int GetCycleIntervalMs()
        {
            long total = (long)CycleIntervalHours * 3600000L
                       + (long)CycleIntervalMinutes * 60000L
                       + (long)CycleIntervalSeconds * 1000L
                       + (long)CycleIntervalMilliseconds;
            if (total > int.MaxValue) total = int.MaxValue;
            return (int)total;
        }

        public string GetHotkeyDisplayString()
        {
            List<string> parts = new List<string>();
            if ((HotkeyModifiers & 2) != 0) parts.Add("Ctrl");
            if ((HotkeyModifiers & 1) != 0) parts.Add("Alt");
            if ((HotkeyModifiers & 4) != 0) parts.Add("Shift");
            parts.Add(Hotkey.ToString());
            return string.Join(" + ", parts.ToArray());
        }
    }

    public class MainForm : Form
    {
        // API Nativa do Windows (user32.dll) - 100% Oficial da Microsoft
        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MouseHookData
        {
            public NativePoint Point;
            public uint MouseData;
            public uint Flags;
            public uint Time;
            public UIntPtr ExtraInfo;
        }

        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc callback, IntPtr moduleHandle, uint threadId);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hookHandle);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hookHandle, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(NativePoint point);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string moduleName);

        private const int HOTKEY_ID = 9000;
        private const int RECORD_ESCAPE_HOTKEY_ID = 9001;
        private const int WM_HOTKEY = 0x0312;
        private const int WH_MOUSE_LL = 14;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_XBUTTONDOWN = 0x020B;
        private const uint LLMHF_INJECTED = 0x00000001;
        private const uint VK_ESCAPE = 0x1B;

        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        private const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        private const uint MOUSEEVENTF_MIDDLEUP = 0x0040;

        private ClickSettings settings = new ClickSettings();
        private volatile bool isClicking = false;
        private bool isRecording = false;
        private Thread clickThread = null;
        private IntPtr mouseHookHandle = IntPtr.Zero;
        private LowLevelMouseProc mouseHookProc;
        private bool escapeHotkeyRegistered = false;
        private readonly uint currentProcessId = (uint)Process.GetCurrentProcess().Id;
        private List<Point> recordingPoints = new List<Point>();

        private MenuStrip menuStrip;
        private Button btnPlay;
        private Button btnRecord;
        private Button btnMore;
        private ToolTip mainToolTip;
        public event Action RecordingStateChanged;

        public bool IsRecording
        {
            get { return isRecording; }
        }

        public MainForm()
        {
            settings.Load();
            InitializeComponent();
            UpdateUI();
        }

        private void InitializeComponent()
        {
            this.Text = "GS Auto Clicker 3.1.4 (Local)";
            this.ClientSize = new Size(210, 62);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = settings.AlwaysOnTop;
            this.BackColor = SystemColors.Control;
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                this.Icon = SystemIcons.Application;
            }

            // Menu Superior idêntico ao GS Auto Clicker
            menuStrip = new MenuStrip();

            ToolStripMenuItem menuOptions = new ToolStripMenuItem("&Options");

            // Options -> Clicking
            ToolStripMenuItem menuClicking = new ToolStripMenuItem("&Clicking");
            ToolStripMenuItem itemClickingOptions = new ToolStripMenuItem("&Options...");
            itemClickingOptions.Click += (s, e) => OpenClickingOptions();
            ToolStripMenuItem itemClickingRepeat = new ToolStripMenuItem("&Repeat...");
            itemClickingRepeat.Click += (s, e) => OpenRepeatOptions();
            menuClicking.DropDownItems.Add(itemClickingOptions);
            menuClicking.DropDownItems.Add(itemClickingRepeat);

            // Options -> Recording
            ToolStripMenuItem menuRecording = new ToolStripMenuItem("&Recording");
            ToolStripMenuItem itemMultipleClicks = new ToolStripMenuItem("&Multiple clicks...");
            itemMultipleClicks.Click += (s, e) => OpenMultipleClicksOptions();
            menuRecording.DropDownItems.Add(itemMultipleClicks);

            // Options -> Settings
            ToolStripMenuItem menuSettings = new ToolStripMenuItem("&Settings");
            ToolStripMenuItem itemHotkey = new ToolStripMenuItem("&Hotkey...");
            itemHotkey.Click += (s, e) => OpenHotkeyOptions();
            ToolStripMenuItem itemView = new ToolStripMenuItem("&View...");
            itemView.Click += (s, e) => OpenViewOptions();
            menuSettings.DropDownItems.Add(itemHotkey);
            menuSettings.DropDownItems.Add(itemView);

            menuOptions.DropDownItems.Add(menuClicking);
            menuOptions.DropDownItems.Add(menuRecording);
            menuOptions.DropDownItems.Add(menuSettings);

            // Help Menu
            ToolStripMenuItem menuHelp = new ToolStripMenuItem("&Help");
            ToolStripMenuItem itemAbout = new ToolStripMenuItem("&About...");
            itemAbout.Click += (s, e) =>
            {
                MessageBox.Show(
                    "GS Auto Clicker (Versão Própria e Auditável)\n\n" +
                    "• Compilado localmente com o compilador nativo do Windows (csc.exe).\n" +
                    "• Sem bibliotecas externas e sem conexão de rede.\n" +
                    "• Código-fonte 100% aberto em GSAutoClicker.cs.",
                    "Sobre o Programa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };
            menuHelp.DropDownItems.Add(itemAbout);

            menuStrip.Items.Add(menuOptions);
            menuStrip.Items.Add(menuHelp);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            mainToolTip = new ToolTip();
            btnPlay = new Button()
            {
                Text = "",
                Location = new Point(24, 28),
                Size = new Size(42, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = SystemColors.Control,
                UseVisualStyleBackColor = false,
                AccessibleName = "Play / Stop"
            };
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.Click += (s, e) => ToggleClicking();
            btnPlay.Paint += PaintPlayButton;

            btnRecord = new Button()
            {
                Text = "",
                Location = new Point(75, 28),
                Size = new Size(42, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = SystemColors.Control,
                UseVisualStyleBackColor = false,
                AccessibleName = "Gravar cliques"
            };
            btnRecord.FlatAppearance.BorderSize = 0;
            btnRecord.Click += (s, e) => ToggleRecording();
            btnRecord.Paint += PaintRecordButton;

            btnMore = new Button()
            {
                Text = "More",
                Location = new Point(126, 28),
                Size = new Size(60, 28)
            };
            btnMore.Click += (s, e) => OpenMultipleClicksOptions();

            this.Controls.AddRange(new Control[] { btnPlay, btnRecord, btnMore });
            UpdateButtonToolTips();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterCurrentHotkey();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopClicking();
            if (clickThread != null && clickThread.IsAlive)
            {
                clickThread.Join(1000);
            }
            try
            {
                StopRecording();
            }
            finally
            {
                UnhookMouseHook();
                if (escapeHotkeyRegistered)
                {
                    UnregisterHotKey(this.Handle, RECORD_ESCAPE_HOTKEY_ID);
                    escapeHotkeyRegistered = false;
                }
            }
            settings.Save();
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            base.OnFormClosing(e);
            mainToolTip.Dispose();
        }

        public void RegisterCurrentHotkey()
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            bool ok = RegisterHotKey(this.Handle, HOTKEY_ID, settings.HotkeyModifiers, (uint)settings.Hotkey);
            if (!ok)
            {
                MessageBox.Show(
                    "Não foi possível registrar a tecla de atalho " + settings.GetHotkeyDisplayString() + ".\n" +
                    "Ela pode estar em uso por outro programa. Escolha outra em Options -> Settings -> Hotkey.",
                    "Aviso de Atalho",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int hotkeyId = m.WParam.ToInt32();
                if (hotkeyId == RECORD_ESCAPE_HOTKEY_ID)
                {
                    StopRecording();
                }
                else if (hotkeyId == HOTKEY_ID)
                {
                    if (isRecording)
                        StopRecording();
                    else
                        ToggleClicking();
                }
            }
            base.WndProc(ref m);
        }

        private void UpdateUI()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(UpdateUI));
                return;
            }

            this.TopMost = settings.AlwaysOnTop;
            UpdateButtonToolTips();
            btnPlay.Enabled = !isRecording;
            btnPlay.Invalidate();
            btnRecord.Invalidate();
        }

        private void UpdateButtonToolTips()
        {
            string hotkey = settings.GetHotkeyDisplayString();
            mainToolTip.SetToolTip(btnPlay, "Play / Stop (" + hotkey + ")");
            mainToolTip.SetToolTip(btnRecord, isRecording
                ? "Parar gravação / ESC para parar"
                : "Gravar cliques / ESC para parar");
            mainToolTip.SetToolTip(btnMore, "Gerenciar pontos gravados");
        }

        private void PaintPlayButton(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = ((Control)sender).ClientRectangle;

            if (isClicking)
            {
                Rectangle stopBounds = new Rectangle(
                    (bounds.Width - 12) / 2,
                    (bounds.Height - 12) / 2,
                    12,
                    12
                );
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    stopBounds, Color.FromArgb(255, 110, 100), Color.FromArgb(175, 0, 0), LinearGradientMode.Vertical))
                using (Pen outline = new Pen(Color.FromArgb(140, 0, 0), 1F))
                {
                    graphics.FillRectangle(brush, stopBounds);
                    graphics.DrawRectangle(outline, stopBounds);
                }
                return;
            }

            Point[] triangle = new Point[]
            {
                new Point((bounds.Width - 14) / 2, (bounds.Height - 20) / 2),
                new Point((bounds.Width - 14) / 2, (bounds.Height + 20) / 2),
                new Point((bounds.Width + 12) / 2, bounds.Height / 2)
            };
            using (LinearGradientBrush brush = new LinearGradientBrush(
                bounds, Color.FromArgb(120, 235, 125), Color.FromArgb(0, 125, 35), LinearGradientMode.Vertical))
            using (Pen outline = new Pen(Color.FromArgb(0, 105, 30), 1F))
            {
                graphics.FillPolygon(brush, triangle);
                graphics.DrawPolygon(outline, triangle);
            }
        }

        private void PaintRecordButton(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = ((Control)sender).ClientRectangle;
            Rectangle dot = new Rectangle(
                (bounds.Width - 18) / 2,
                (bounds.Height - 18) / 2,
                18,
                18
            );

            using (LinearGradientBrush brush = new LinearGradientBrush(
                dot, Color.FromArgb(255, 130, 130), Color.FromArgb(175, 0, 0), LinearGradientMode.Vertical))
            using (Pen outline = new Pen(Color.FromArgb(145, 0, 0), 1F))
            {
                graphics.FillEllipse(brush, dot);
                graphics.DrawEllipse(outline, dot);
            }

            Rectangle shine = new Rectangle(dot.X + 4, dot.Y + 2, 10, 5);
            using (SolidBrush gloss = new SolidBrush(Color.FromArgb(120, Color.White)))
            {
                graphics.FillEllipse(gloss, shine);
            }

            if (isRecording)
            {
                Rectangle activeRing = new Rectangle(dot.X - 3, dot.Y - 3, dot.Width + 6, dot.Height + 6);
                using (Pen activeOutline = new Pen(Color.FromArgb(210, 0, 0), 2F))
                {
                    graphics.DrawEllipse(activeOutline, activeRing);
                }
            }
        }

        private void ToggleClicking()
        {
            if (isRecording)
            {
                StopRecording();
                return;
            }

            if (isClicking)
            {
                StopClicking();
            }
            else
            {
                StartClicking();
            }
        }

        private void StartClicking()
        {
            if (isClicking || isRecording) return;

            isClicking = true;
            if (settings.HideWhenClicking)
            {
                this.WindowState = FormWindowState.Minimized;
            }

            UpdateUI();

            Point initialCursorPos = Cursor.Position;

            clickThread = new Thread(() =>
            {
                Random rng = new Random();
                int executedCycles = 0;

                try
                {
                    while (isClicking)
                    {
                        if (settings.EnableMultipleClicks && settings.RecordedPoints.Count > 0)
                        {
                            // Executa a sequência de múltiplos pontos
                            for (int i = 0; i < settings.RecordedPoints.Count; i++)
                            {
                                if (!isClicking) break;
                                Point pt = settings.RecordedPoints[i];
                                SetCursorPos(pt.X, pt.Y);
                                PerformMouseClick(pt.X, pt.Y);

                                if (i < settings.RecordedPoints.Count - 1)
                                {
                                    if (!WaitInterruptibleInterval(settings.Milliseconds))
                                    {
                                        break;
                                    }
                                }
                            }

                            if (!isClicking) break;
                        }
                        else
                        {
                            // Clique único onde o mouse estiver (ou travado)
                            Point target = settings.FreezePointer ? initialCursorPos : Cursor.Position;
                            if (settings.FreezePointer)
                            {
                                SetCursorPos(target.X, target.Y);
                            }
                            PerformMouseClick(target.X, target.Y);
                        }

                        executedCycles++;
                        if (!settings.RepeatUntilStopped && executedCycles >= settings.RepeatCount)
                        {
                            break;
                        }

                        if (settings.EnableCycleInterval && !WaitCycleInterval(rng))
                        {
                            break;
                        }
                    }
                }
                finally
                {
                    // Se o modo era MouseDown, garante soltar o botão ao parar
                    if (settings.ClickType == ClickActionType.MouseDown)
                    {
                        ReleaseMouseButton();
                    }

                    isClicking = false;
                    UpdateUI();

                    if (settings.AfterClick == AfterClickAction.Quit && !this.IsDisposed)
                    {
                        this.BeginInvoke(new Action(() => this.Close()));
                    }
                }
            });

            clickThread.IsBackground = true;
            clickThread.Start();
        }

        private bool WaitCycleInterval(Random rng)
        {
            long interval = settings.GetCycleIntervalMs();
            if (settings.RandomOffsetMs > 0)
            {
                interval += rng.Next(0, settings.RandomOffsetMs + 1);
            }
            if (interval > int.MaxValue) interval = int.MaxValue;

            return WaitInterruptibleInterval(interval);
        }

        private bool WaitInterruptibleInterval(long interval)
        {
            if (interval <= 0) return isClicking;

            Stopwatch sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < interval)
            {
                if (!isClicking) return false;
                long remaining = interval - sw.ElapsedMilliseconds;
                if (remaining > 15)
                    Thread.Sleep(10);
                else if (remaining > 1)
                    Thread.Sleep(1);
                else
                    Thread.SpinWait(100);
            }
            return isClicking;
        }

        private void StopClicking()
        {
            isClicking = false;
            UpdateUI();
        }

        public void ToggleRecording()
        {
            if (isRecording)
            {
                StopRecording();
                return;
            }

            if (isClicking) StopClicking();
            if (clickThread != null && clickThread.IsAlive && !clickThread.Join(1000))
            {
                MessageBox.Show(
                    "A reprodução ainda está encerrando. Tente iniciar a gravação novamente.",
                    "Gravação não iniciada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            recordingPoints = new List<Point>();
            mouseHookProc = MouseHookCallback;
            mouseHookHandle = SetWindowsHookEx(WH_MOUSE_LL, mouseHookProc, GetModuleHandle(null), 0);
            if (mouseHookHandle == IntPtr.Zero)
            {
                int error = Marshal.GetLastWin32Error();
                mouseHookProc = null;
                MessageBox.Show(
                    "Não foi possível iniciar a gravação global do mouse: " + new Win32Exception(error).Message,
                    "Erro de gravação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            isRecording = true;
            escapeHotkeyRegistered = RegisterHotKey(this.Handle, RECORD_ESCAPE_HOTKEY_ID, 0, VK_ESCAPE);
            UpdateUI();
            NotifyRecordingStateChanged();

            if (!escapeHotkeyRegistered)
            {
                MessageBox.Show(
                    "A gravação começou, mas ESC não pôde ser registrado globalmente. Use o botão para parar ou a hotkey configurada.",
                    "Aviso de gravação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void StopRecording()
        {
            if (!isRecording && mouseHookHandle == IntPtr.Zero) return;

            try
            {
                isRecording = false;
                settings.RecordedPoints = new List<Point>(recordingPoints);
                if (settings.RecordedPoints.Count > 0)
                {
                    settings.EnableMultipleClicks = true;
                }
                settings.Save();
            }
            finally
            {
                isRecording = false;
                UnhookMouseHook();
                if (escapeHotkeyRegistered)
                {
                    UnregisterHotKey(this.Handle, RECORD_ESCAPE_HOTKEY_ID);
                    escapeHotkeyRegistered = false;
                }
                mouseHookProc = null;
                UpdateUI();
                NotifyRecordingStateChanged();
            }
        }

        private void UnhookMouseHook()
        {
            IntPtr hook = mouseHookHandle;
            mouseHookHandle = IntPtr.Zero;
            if (hook != IntPtr.Zero && !UnhookWindowsHookEx(hook) && !this.IsDisposed)
            {
                int error = Marshal.GetLastWin32Error();
                MessageBox.Show(
                    "Não foi possível encerrar o hook global do mouse: " + new Win32Exception(error).Message,
                    "Erro ao encerrar gravação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && isRecording)
            {
                int message = wParam.ToInt32();
                if (message == WM_LBUTTONDOWN || message == WM_RBUTTONDOWN ||
                    message == WM_MBUTTONDOWN || message == WM_XBUTTONDOWN)
                {
                    MouseHookData data = (MouseHookData)Marshal.PtrToStructure(lParam, typeof(MouseHookData));
                    if ((data.Flags & LLMHF_INJECTED) == 0 && !IsOwnApplicationWindow(data.Point))
                    {
                        recordingPoints.Add(new Point(data.Point.X, data.Point.Y));
                    }
                }
            }

            return CallNextHookEx(mouseHookHandle, nCode, wParam, lParam);
        }

        private bool IsOwnApplicationWindow(NativePoint point)
        {
            IntPtr window = WindowFromPoint(point);
            if (window == IntPtr.Zero) return false;
            uint processId;
            GetWindowThreadProcessId(window, out processId);
            return processId == currentProcessId;
        }

        private void NotifyRecordingStateChanged()
        {
            Action handler = RecordingStateChanged;
            if (handler != null) handler();
        }

        private void PerformMouseClick(int x, int y)
        {
            uint downFlag = MOUSEEVENTF_LEFTDOWN;
            uint upFlag = MOUSEEVENTF_LEFTUP;

            if (settings.MouseButton == MouseButtonType.Right)
            {
                downFlag = MOUSEEVENTF_RIGHTDOWN;
                upFlag = MOUSEEVENTF_RIGHTUP;
            }
            else if (settings.MouseButton == MouseButtonType.Middle)
            {
                downFlag = MOUSEEVENTF_MIDDLEDOWN;
                upFlag = MOUSEEVENTF_MIDDLEUP;
            }

            switch (settings.ClickType)
            {
                case ClickActionType.Single:
                    mouse_event(downFlag | upFlag, x, y, 0, UIntPtr.Zero);
                    break;
                case ClickActionType.Double:
                    mouse_event(downFlag | upFlag, x, y, 0, UIntPtr.Zero);
                    Thread.Sleep(10);
                    mouse_event(downFlag | upFlag, x, y, 0, UIntPtr.Zero);
                    break;
                case ClickActionType.MouseDown:
                    mouse_event(downFlag, x, y, 0, UIntPtr.Zero);
                    break;
                case ClickActionType.MouseUp:
                    mouse_event(upFlag, x, y, 0, UIntPtr.Zero);
                    break;
            }
        }

        private void ReleaseMouseButton()
        {
            uint upFlag = MOUSEEVENTF_LEFTUP;
            if (settings.MouseButton == MouseButtonType.Right) upFlag = MOUSEEVENTF_RIGHTUP;
            else if (settings.MouseButton == MouseButtonType.Middle) upFlag = MOUSEEVENTF_MIDDLEUP;
            Point p = Cursor.Position;
            mouse_event(upFlag, p.X, p.Y, 0, UIntPtr.Zero);
        }

        // ==================== DIÁLOGOS DE CONFIGURAÇÃO ====================

        private void OpenClickingOptions()
        {
            StopClicking();
            using (ClickingOptionsForm dlg = new ClickingOptionsForm(settings))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    settings.Save();
                    UpdateUI();
                }
            }
        }

        private void OpenRepeatOptions()
        {
            StopClicking();
            using (RepeatOptionsForm dlg = new RepeatOptionsForm(settings))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    settings.Save();
                    UpdateUI();
                }
            }
        }

        private void OpenMultipleClicksOptions()
        {
            StopClicking();
            using (MultipleClicksForm dlg = new MultipleClicksForm(settings, this))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    settings.Save();
                    UpdateUI();
                }
            }
        }

        private void OpenHotkeyOptions()
        {
            StopClicking();
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            using (HotkeyForm dlg = new HotkeyForm(settings))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    settings.Save();
                }
            }
            RegisterCurrentHotkey();
            UpdateUI();
        }

        private void OpenViewOptions()
        {
            StopClicking();
            using (ViewOptionsForm dlg = new ViewOptionsForm(settings))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    settings.Save();
                    UpdateUI();
                }
            }
        }
    }

    // -------------------------------------------------------------------------
    // 1. Janela: Options -> Clicking -> Options...
    // -------------------------------------------------------------------------
    public class ClickingOptionsForm : Form
    {
        private ComboBox cmbButton;
        private ComboBox cmbClickType;
        private CheckBox chkFreeze;
        private ComboBox cmbAfter;
        private ClickSettings settings;

        public ClickingOptionsForm(ClickSettings settings)
        {
            this.settings = settings;
            this.Text = "Clicking Options";
            this.Size = new Size(310, 230);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblBtn = new Label() { Text = "Mouse button:", Location = new Point(20, 23), Size = new Size(100, 20) };
            cmbButton = new ComboBox() { Location = new Point(130, 20), Size = new Size(140, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbButton.Items.AddRange(new object[] { "Left", "Middle", "Right" });
            cmbButton.SelectedIndex = (int)settings.MouseButton;

            Label lblType = new Label() { Text = "Click type:", Location = new Point(20, 58), Size = new Size(100, 20) };
            cmbClickType = new ComboBox() { Location = new Point(130, 55), Size = new Size(140, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbClickType.Items.AddRange(new object[] { "Single", "Double", "Mouse Down", "Mouse Up" });
            cmbClickType.SelectedIndex = (int)settings.ClickType;

            chkFreeze = new CheckBox()
            {
                Text = "Freeze pointer (only single click)",
                Location = new Point(20, 95),
                Size = new Size(250, 22),
                Checked = settings.FreezePointer
            };

            Label lblAfter = new Label() { Text = "After clicking:", Location = new Point(20, 128), Size = new Size(100, 20) };
            cmbAfter = new ComboBox() { Location = new Point(130, 125), Size = new Size(140, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAfter.Items.AddRange(new object[] { "Idle", "Quit" });
            cmbAfter.SelectedIndex = (int)settings.AfterClick;

            Button btnOk = new Button() { Text = "OK", Location = new Point(110, 160), Size = new Size(75, 26), DialogResult = DialogResult.OK };
            btnOk.Click += (s, e) =>
            {
                settings.MouseButton = (MouseButtonType)cmbButton.SelectedIndex;
                settings.ClickType = (ClickActionType)cmbClickType.SelectedIndex;
                settings.FreezePointer = chkFreeze.Checked;
                settings.AfterClick = (AfterClickAction)cmbAfter.SelectedIndex;
            };

            Button btnCancel = new Button() { Text = "Cancel", Location = new Point(195, 160), Size = new Size(75, 26), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblBtn, cmbButton, lblType, cmbClickType, chkFreeze, lblAfter, cmbAfter, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }

    // -------------------------------------------------------------------------
    // 2. Janela: Options -> Clicking -> Repeat...
    // -------------------------------------------------------------------------
    public class RepeatOptionsForm : Form
    {
        private RadioButton rbRepeatCount;
        private RadioButton rbUntilStopped;
        private NumericUpDown numRepeat;
        private CheckBox chkCycleInterval;
        private NumericUpDown numCycleHours, numCycleMins, numCycleSecs, numMs;
        private Label lblCycleHours, lblCycleMins, lblCycleSecs;
        private ClickSettings settings;

        public RepeatOptionsForm(ClickSettings settings)
        {
            this.settings = settings;
            this.Text = "Repeat setting";
            this.Size = new Size(340, 255);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            GroupBox grpRepeat = new GroupBox() { Location = new Point(12, 10), Size = new Size(300, 78) };

            rbRepeatCount = new RadioButton() { Text = "Repeat", Location = new Point(12, 14), Size = new Size(65, 22), Checked = !settings.RepeatUntilStopped };
            numRepeat = new NumericUpDown() { Location = new Point(82, 12), Size = new Size(75, 22), Minimum = 1, Maximum = 1000000, Value = settings.RepeatCount };
            Label lblTimes = new Label() { Text = "times", Location = new Point(163, 15), Size = new Size(45, 20) };

            rbUntilStopped = new RadioButton() { Text = "Repeat until stopped", Location = new Point(12, 43), Size = new Size(190, 22), Checked = settings.RepeatUntilStopped };

            grpRepeat.Controls.AddRange(new Control[] { rbRepeatCount, numRepeat, lblTimes, rbUntilStopped });

            chkCycleInterval = new CheckBox()
            {
                Text = "Interval:",
                Location = new Point(12, 101),
                Size = new Size(72, 22),
                Checked = settings.EnableCycleInterval
            };
            numCycleHours = new NumericUpDown() { Location = new Point(88, 99), Size = new Size(40, 22), Minimum = 0, Maximum = 999, Value = settings.CycleIntervalHours };
            lblCycleHours = new Label() { Text = "hrs", Location = new Point(130, 102), Size = new Size(27, 18) };
            numCycleMins = new NumericUpDown() { Location = new Point(159, 99), Size = new Size(40, 22), Minimum = 0, Maximum = 59, Value = settings.CycleIntervalMinutes };
            lblCycleMins = new Label() { Text = "mins", Location = new Point(201, 102), Size = new Size(29, 18) };
            numCycleSecs = new NumericUpDown() { Location = new Point(232, 99), Size = new Size(40, 22), Minimum = 0, Maximum = 59, Value = settings.CycleIntervalSeconds };
            lblCycleSecs = new Label() { Text = "secs", Location = new Point(274, 102), Size = new Size(32, 18) };
            chkCycleInterval.CheckedChanged += (s, e) => UpdateCycleIntervalControls();
            UpdateCycleIntervalControls();

            Label lblSpeed = new Label() { Text = "Velocidade entre cliques:", Location = new Point(12, 140), Size = new Size(168, 22) };
            numMs = new NumericUpDown() { Location = new Point(181, 138), Size = new Size(65, 22), Minimum = 0, Maximum = 999, Value = settings.Milliseconds };
            Label lblMs = new Label() { Text = "ms", Location = new Point(250, 141), Size = new Size(25, 18) };

            Button btnOk = new Button() { Text = "Ok", Location = new Point(85, 178), Size = new Size(75, 26), DialogResult = DialogResult.OK };
            btnOk.Click += (s, e) =>
            {
                settings.RepeatUntilStopped = rbUntilStopped.Checked;
                settings.RepeatCount = (int)numRepeat.Value;
                settings.Milliseconds = (int)numMs.Value;
                settings.EnableCycleInterval = chkCycleInterval.Checked;
                settings.CycleIntervalHours = (int)numCycleHours.Value;
                settings.CycleIntervalMinutes = (int)numCycleMins.Value;
                settings.CycleIntervalSeconds = (int)numCycleSecs.Value;
            };

            Button btnCancel = new Button() { Text = "Cancel", Location = new Point(170, 178), Size = new Size(75, 26), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] {
                grpRepeat, chkCycleInterval, numCycleHours, lblCycleHours, numCycleMins, lblCycleMins,
                numCycleSecs, lblCycleSecs, lblSpeed, numMs, lblMs, btnOk, btnCancel
            });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        private void UpdateCycleIntervalControls()
        {
            bool enabled = chkCycleInterval.Checked;
            numCycleHours.Enabled = numCycleMins.Enabled = numCycleSecs.Enabled = enabled;
            lblCycleHours.Enabled = lblCycleMins.Enabled = lblCycleSecs.Enabled = enabled;
        }
    }

    // -------------------------------------------------------------------------
    // 3. Janela: Options -> Recording -> Multiple clicks...
    // -------------------------------------------------------------------------
    public class MultipleClicksForm : Form
    {
        private CheckBox chkEnable;
        private ListBox lstPoints;
        private Button btnRecordAll;
        private Button btnPick;
        private Button btnClear;
        private ClickSettings settings;
        private MainForm mainForm;
        private List<Point> tempPoints;

        public MultipleClicksForm(ClickSettings settings, MainForm mainForm)
        {
            this.settings = settings;
            this.mainForm = mainForm;
            this.tempPoints = new List<Point>(settings.RecordedPoints);

            this.Text = "Multiple Clicks";
            this.Size = new Size(340, 310);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            chkEnable = new CheckBox()
            {
                Text = "Record and replay multiple clicks",
                Location = new Point(15, 15),
                Size = new Size(300, 22),
                Checked = settings.EnableMultipleClicks
            };

            Label lblList = new Label() { Text = "Clicks:", Location = new Point(15, 42), Size = new Size(100, 18) };
            lstPoints = new ListBox() { Location = new Point(15, 62), Size = new Size(185, 155) };

            btnRecordAll = new Button() { Text = "Record all", Location = new Point(210, 62), Size = new Size(100, 28) };
            btnRecordAll.Click += (s, e) => mainForm.ToggleRecording();

            btnPick = new Button() { Text = "Pick point", Location = new Point(210, 98), Size = new Size(100, 28) };
            btnPick.Click += (s, e) => PickScreenPoint();

            Button btnRemove = new Button() { Text = "Remove", Location = new Point(210, 134), Size = new Size(100, 28) };
            btnRemove.Click += (s, e) =>
            {
                int idx = lstPoints.SelectedIndex;
                if (idx >= 0 && idx < tempPoints.Count)
                {
                    tempPoints.RemoveAt(idx);
                    RefreshPointsList();
                }
            };

            btnClear = new Button() { Text = "Clear", Location = new Point(210, 170), Size = new Size(100, 28) };
            btnClear.Click += (s, e) =>
            {
                tempPoints.Clear();
                RefreshPointsList();
            };

            Button btnOk = new Button() { Text = "OK", Location = new Point(150, 238), Size = new Size(75, 26), DialogResult = DialogResult.OK };
            btnOk.Click += (s, e) =>
            {
                settings.EnableMultipleClicks = chkEnable.Checked;
                settings.RecordedPoints = new List<Point>(tempPoints);
            };

            Button btnCancel = new Button() { Text = "Cancel", Location = new Point(235, 238), Size = new Size(75, 26), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { chkEnable, lblList, lstPoints, btnRecordAll, btnPick, btnRemove, btnClear, btnOk, btnCancel });
            this.AcceptButton = btnOk;

            mainForm.RecordingStateChanged += OnRecordingStateChanged;
            this.FormClosed += (s, e) => mainForm.RecordingStateChanged -= OnRecordingStateChanged;
            OnRecordingStateChanged();
        }

        private void OnRecordingStateChanged()
        {
            if (this.IsDisposed) return;
            btnRecordAll.Text = mainForm.IsRecording ? "Stop recording" : "Record all";
            if (!mainForm.IsRecording)
            {
                tempPoints = new List<Point>(settings.RecordedPoints);
                chkEnable.Checked = settings.EnableMultipleClicks;
                RefreshPointsList();
            }
        }

        private void RefreshPointsList()
        {
            lstPoints.Items.Clear();
            for (int i = 0; i < tempPoints.Count; i++)
            {
                lstPoints.Items.Add(string.Format("{0}:  X={1}, Y={2}", i + 1, tempPoints[i].X, tempPoints[i].Y));
            }
        }

        private void PickScreenPoint()
        {
            if (mainForm.IsRecording)
            {
                mainForm.ToggleRecording();
            }
            chkEnable.Checked = true;
            this.Hide();
            if (mainForm != null) mainForm.Hide();

            using (ScreenPickerOverlay overlay = new ScreenPickerOverlay())
            {
                if (overlay.ShowDialog() == DialogResult.OK)
                {
                    tempPoints.Add(overlay.PickedPoint);
                    RefreshPointsList();
                }
            }

            if (mainForm != null) mainForm.Show();
            this.Show();
            this.Activate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && mainForm.IsRecording)
            {
                mainForm.ToggleRecording();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    // Overlay transparente para capturar o clique em qualquer lugar da tela ("Pick point")
    public class ScreenPickerOverlay : Form
    {
        public Point PickedPoint { get; private set; }
        private Label lblHint;

        public ScreenPickerOverlay()
        {
            Rectangle virtualScreen = SystemInformation.VirtualScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.Bounds = virtualScreen;
            this.TopMost = true;
            this.BackColor = Color.Black;
            this.Opacity = 0.20;
            this.Cursor = Cursors.Cross;
            this.ShowInTaskbar = false;
            this.KeyPreview = true;

            lblHint = new Label()
            {
                Text = "Clique em qualquer ponto da tela para gravar a coordenada (Pressione ESC para cancelar)",
                AutoSize = false,
                Size = new Size(600, 36),
                Location = new Point((this.Width - 600) / 2, 30),
                BackColor = Color.Yellow,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblHint);

            this.MouseDown += OnOverlayMouseDown;
            lblHint.MouseDown += OnOverlayMouseDown;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
            };
        }

        private void OnOverlayMouseDown(object sender, MouseEventArgs e)
        {
            PickedPoint = Cursor.Position;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    // -------------------------------------------------------------------------
    // 4. Janela: Options -> Settings -> Hotkey...
    // -------------------------------------------------------------------------
    public class HotkeyForm : Form
    {
        private Button btnCapture;
        private TextBox txtKey;
        private ClickSettings settings;
        private bool waitingForKey = false;
        private Keys tempKey;
        private uint tempModifiers;

        public HotkeyForm(ClickSettings settings)
        {
            this.settings = settings;
            this.tempKey = settings.Hotkey;
            this.tempModifiers = settings.HotkeyModifiers;

            this.Text = "Hotkey Setting";
            this.Size = new Size(300, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.KeyPreview = true;

            btnCapture = new Button() { Text = "Click/Stop", Location = new Point(20, 25), Size = new Size(105, 28) };
            btnCapture.Click += (s, e) =>
            {
                waitingForKey = true;
                txtKey.Text = "Press any key...";
                txtKey.BackColor = Color.LightYellow;
            };

            txtKey = new TextBox()
            {
                Location = new Point(135, 28),
                Size = new Size(130, 25),
                ReadOnly = true,
                TextAlign = HorizontalAlignment.Center,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = FormatHotkey(tempModifiers, tempKey)
            };

            Button btnOk = new Button() { Text = "OK", Location = new Point(105, 72), Size = new Size(75, 26), DialogResult = DialogResult.OK };
            btnOk.Click += (s, e) =>
            {
                settings.Hotkey = tempKey;
                settings.HotkeyModifiers = tempModifiers;
            };

            Button btnCancel = new Button() { Text = "Cancel", Location = new Point(190, 72), Size = new Size(75, 26), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { btnCapture, txtKey, btnOk, btnCancel });
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (waitingForKey)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;

                // Ignora se apenas Control, Shift ou Alt foi pressionado sozinho
                if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu)
                    return;

                uint mods = 0;
                if (e.Alt) mods |= 1;
                if (e.Control) mods |= 2;
                if (e.Shift) mods |= 4;

                tempKey = e.KeyCode;
                tempModifiers = mods;
                waitingForKey = false;

                txtKey.Text = FormatHotkey(tempModifiers, tempKey);
                txtKey.BackColor = SystemColors.Window;
                return;
            }
            base.OnKeyDown(e);
        }

        private string FormatHotkey(uint mods, Keys key)
        {
            List<string> parts = new List<string>();
            if ((mods & 2) != 0) parts.Add("Ctrl");
            if ((mods & 1) != 0) parts.Add("Alt");
            if ((mods & 4) != 0) parts.Add("Shift");
            parts.Add(key.ToString());
            return string.Join(" + ", parts.ToArray());
        }
    }

    // -------------------------------------------------------------------------
    // 5. Janela: Options -> Settings -> View...
    // -------------------------------------------------------------------------
    public class ViewOptionsForm : Form
    {
        private CheckBox chkTopMost;
        private CheckBox chkHide;

        public ViewOptionsForm(ClickSettings settings)
        {
            this.Text = "View Settings";
            this.Size = new Size(280, 155);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            chkTopMost = new CheckBox()
            {
                Text = "Always on top (Sempre visível)",
                Location = new Point(20, 20),
                Size = new Size(220, 22),
                Checked = settings.AlwaysOnTop
            };

            chkHide = new CheckBox()
            {
                Text = "Minimize when clicking",
                Location = new Point(20, 48),
                Size = new Size(220, 22),
                Checked = settings.HideWhenClicking
            };

            Button btnOk = new Button() { Text = "OK", Location = new Point(90, 82), Size = new Size(75, 26), DialogResult = DialogResult.OK };
            btnOk.Click += (s, e) =>
            {
                settings.AlwaysOnTop = chkTopMost.Checked;
                settings.HideWhenClicking = chkHide.Checked;
            };

            Button btnCancel = new Button() { Text = "Cancel", Location = new Point(175, 82), Size = new Size(75, 26), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { chkTopMost, chkHide, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }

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
}
