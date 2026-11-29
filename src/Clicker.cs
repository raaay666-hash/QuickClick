using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("连点器")]
[assembly: AssemblyDescription("通过全局 F6 控制鼠标连点")]
[assembly: AssemblyProduct("连点器")]
[assembly: AssemblyVersion("1.0.0.0")]

namespace QuickClick
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (ClickerForm form = new ClickerForm())
                Application.Run(form);
        }
    }

    internal sealed class ClickerForm : Form
    {
        private static readonly Color Ink = Color.FromArgb(29, 43, 68);
        private static readonly Color Muted = Color.FromArgb(84, 99, 121);
        private static readonly Color Accent = Color.FromArgb(42, 83, 163);
        private static readonly Color Line = Color.FromArgb(228, 233, 239);
        private static readonly Color Paper = Color.FromArgb(245, 247, 250);
        private readonly NumericUpDown intervalInput = new NumericUpDown();
        private readonly NumericUpDown limitInput = new NumericUpDown();
        private readonly ComboBox buttonChoice = new ComboBox();
        private readonly Panel settings = new Panel();
        private readonly Label badge = new Label();
        private readonly Label counter = new Label();
        private readonly Label hint = new Label();
        private readonly Button toggleButton = new Button();
        private readonly Timer timer = new Timer();
        private readonly Stopwatch watch = new Stopwatch();
        private readonly float dpiScale;
        private bool hotkeyAvailable;
        private bool active;
        private bool countingDown;
        private long sent;
        private int interval;
        private int limit;
        private MouseButtons button;

        internal ClickerForm()
        {
            SuspendLayout();
            // The executable is system-DPI aware. Scale the explicit layout once.
            AutoScaleMode = AutoScaleMode.None;
            using (Graphics desktop = Graphics.FromHwnd(IntPtr.Zero))
                dpiScale = desktop.DpiX / 96F;
            Font = new Font("Microsoft YaHei UI", 9F);
            Text = "连点器";
            Name = "ClickerForm";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            BackColor = Paper;
            ForeColor = Ink;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(Pixels(416), Pixels(374));

            PictureBox mark = new PictureBox();
            mark.Image = new Icon(Icon, 48, 48).ToBitmap();
            mark.SizeMode = PictureBoxSizeMode.Zoom;
            Place(this, mark, 20, 21, 46, 46);
            Label title = LabelAt(this, "鼠标连点器", 78, 16, 196, 34);
            title.Font = new Font(Font.FontFamily, 17F, FontStyle.Bold);
            Label subtitle = LabelAt(this, "点击当前光标所在位置", 80, 50, 209, 20);
            subtitle.ForeColor = Muted;
            badge.Name = "statusLabel";
            badge.TextAlign = ContentAlignment.MiddleCenter;
            Place(this, badge, 307, 28, 87, 29);

            settings.BackColor = Color.White;
            Place(this, settings, 20, 86, 376, 158);
            LabelAt(settings, "点击间隔", 16, 12, 112, 26);
            ConfigureNumber(intervalInput, "intervalInput", 10, 60000, 100, 13);
            LabelAt(settings, "毫秒", 322, 12, 48, 26).ForeColor = Muted;
            Divider(51);
            LabelAt(settings, "鼠标按键", 16, 65, 112, 26);
            buttonChoice.Name = "buttonChoice";
            buttonChoice.AccessibleName = "鼠标按键";
            buttonChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            buttonChoice.Items.AddRange(new object[] { "左键", "右键", "中键" });
            buttonChoice.SelectedIndex = 0;
            Place(settings, buttonChoice, 177, 66, 171, 28);
            Divider(104);
            LabelAt(settings, "次数上限", 16, 113, 110, 20);
            Label note = LabelAt(settings, "0 表示不限次数", 16, 134, 154, 16);
            note.Font = new Font(Font.FontFamily, 8F);
            note.ForeColor = Muted;
            ConfigureNumber(limitInput, "limitInput", 0, 9999999, 0, 119);
            LabelAt(settings, "次", 322, 118, 40, 26).ForeColor = Muted;
            limitInput.AccessibleName = "次数上限";
            intervalInput.AccessibleName = "点击间隔（毫秒）";

            LabelAt(this, "本轮已点击", 22, 254, 130, 25).ForeColor = Muted;
            counter.Name = "counterLabel";
            counter.TextAlign = ContentAlignment.MiddleRight;
            counter.Font = new Font(Font.FontFamily, 10F, FontStyle.Bold);
            counter.Text = "0 次";
            Place(this, counter, 165, 252, 228, 28);
            toggleButton.Name = "toggleButton";
            toggleButton.Font = new Font(Font.FontFamily, 11F, FontStyle.Bold);
            toggleButton.FlatStyle = FlatStyle.Flat;
            toggleButton.FlatAppearance.BorderSize = 0;
            toggleButton.ForeColor = Color.White;
            toggleButton.UseVisualStyleBackColor = false;
            toggleButton.Cursor = Cursors.Hand;
            toggleButton.Click += delegate { Toggle(true); };
            Place(this, toggleButton, 20, 287, 376, 43);
            hint.Name = "hintLabel";
            hint.TextAlign = ContentAlignment.MiddleCenter;
            hint.ForeColor = Muted;
            Place(this, hint, 10, 335, 396, 34);
            timer.Tick += OnTick;
            ResumeLayout();
        }

        private int Pixels(int value)
        {
            return (int)Math.Round(value * dpiScale);
        }

        private void Place(Control parent, Control child, int x, int y, int width, int height)
        {
            parent.Controls.Add(child);
            child.SetBounds(Pixels(x), Pixels(y), Pixels(width), Pixels(height));
        }

        private Label LabelAt(Control parent, string value, int x, int y, int width, int height)
        {
            Label label = new Label();
            label.Text = value;
            label.TextAlign = ContentAlignment.MiddleLeft;
            Place(parent, label, x, y, width, height);
            return label;
        }

        private void ConfigureNumber(NumericUpDown input, string name, int min, int max, int value, int y)
        {
            input.Name = name;
            input.Minimum = min;
            input.Maximum = max;
            input.Value = value;
            input.TextAlign = HorizontalAlignment.Left;
            Place(settings, input, 177, y, 134, 28);
        }

        private void Divider(int y)
        {
            Panel line = new Panel();
            line.BackColor = Line;
            Place(settings, line, 16, y, 344, 1);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            hotkeyAvailable = NativeInput.RegisterToggle(Handle);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            timer.Stop();
            if (hotkeyAvailable) NativeInput.UnregisterToggle(Handle);
            hotkeyAvailable = false;
            base.OnHandleDestroyed(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Stop("就绪", IdleHint());
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg == 0x0312 && message.WParam.ToInt32() == NativeInput.ToggleId)
            {
                Toggle(false);
                return;
            }
            base.WndProc(ref message);
        }

        private string IdleHint()
        {
            return hotkeyAvailable ? "将鼠标移到目标上，按 F6 开始。" : "F6 已被占用，请用窗口按钮启停。";
        }

        private void ShowState(string text, bool running)
        {
            badge.Text = text;
            badge.BackColor = running ? Color.FromArgb(219, 239, 234) : Color.FromArgb(229, 235, 245);
            badge.ForeColor = running ? Color.FromArgb(22, 97, 75) : Accent;
            toggleButton.BackColor = running ? Ink : Accent;
            toggleButton.Text = (running ? "停止连点" : "开始连点") + (hotkeyAvailable ? "   F6" : "");
        }

        private void Toggle(bool fromButton)
        {
            if (active)
            {
                Stop("已停止", IdleHint());
                return;
            }
            ValidateChildren();
            interval = (int)intervalInput.Value;
            limit = (int)limitInput.Value;
            button = new[] { MouseButtons.Left, MouseButtons.Right, MouseButtons.Middle }[buttonChoice.SelectedIndex];
            sent = 0;
            counter.Text = "0 次";
            settings.Enabled = false;
            active = true;
            countingDown = fromButton;
            watch.Restart();
            ShowState(fromButton ? "准备中" : "连点中", true);
            hint.Text = fromButton ? "2 秒后开始，请将鼠标移到目标上。" : RunningHint();
            timer.Interval = fromButton ? 100 : 1;
            timer.Start();
        }

        private string RunningHint()
        {
            return hotkeyAvailable ? "按 F6 随时停止。" : "返回本窗口，点击“停止连点”。";
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (!active) return;
            if (countingDown)
            {
                long elapsed = watch.ElapsedMilliseconds;
                if (elapsed < 2000)
                {
                    hint.Text = (elapsed < 1000 ? "2" : "1") + " 秒后开始，请将鼠标移到目标上。";
                    return;
                }
                countingDown = false;
                ShowState("连点中", true);
            }
            if (NativeInput.PointerOverWindow(Handle))
            {
                hint.Text = "光标在本窗口内，移到目标上即可继续。";
                timer.Interval = 40;
                return;
            }
            string error;
            if (!NativeInput.TryClick(button, out error))
            {
                Stop("已中断", error);
                return;
            }
            sent++;
            counter.Text = sent.ToString("N0") + " 次";
            if (limit > 0 && sent >= limit)
            {
                Stop("已完成", IdleHint());
                return;
            }
            hint.Text = RunningHint();
            timer.Interval = interval;
        }

        private void Stop(string status, string message)
        {
            timer.Stop();
            watch.Reset();
            active = false;
            countingDown = false;
            settings.Enabled = true;
            ShowState(status, false);
            hint.Text = message;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Stop();
            base.Dispose(disposing);
            if (disposing) timer.Dispose();
        }
    }
}
