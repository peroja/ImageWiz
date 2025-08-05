using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using ImageWiz;

namespace ImageWiz
{
    public partial class frmToolBox : Form
    {
        private Control boundsPanel;
        public event Action<ToolType> ToolSelected;
        private bool isDocked = false;

        public Color ForegroundColor { get; set; } = Color.White;
        public Color BackgroundColor { get; private set; } = Color.Black;

        public frmToolBox(Control movementBounds)
        {
            InitializeComponent();
            this.TopMost = true;
            this.boundsPanel = movementBounds;
            this.Move += FrmToolBox_Move;
            ApplyDarkTheme();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            pnlVorgroundColor.Click += pnlVorgroundColor_Click;
            pnlBackgroundColor.Click += pnlBackgroundColor_Click;

            foreach (var ctrl in this.Controls)
            {
                if (ctrl is Button btn && btn.Tag != null)
                {
                    btn.Click += ToolButton_Click;
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                if (this.FormBorderStyle == FormBorderStyle.None)
                {
                    this.FormBorderStyle = FormBorderStyle.Sizable;
                    this.WindowState = FormWindowState.Normal;
                }
                else
                {
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.WindowState = FormWindowState.Normal;
                }
            }
        }

        private void ApplyDarkTheme()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.Gainsboro;

            pnlVorgroundColor.BackColor = ForegroundColor;
            pnlBackgroundColor.BackColor = BackgroundColor;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = Color.FromArgb(50, 50, 50);
                    btn.ForeColor = Color.WhiteSmoke;
                    btn.FlatAppearance.BorderColor = Color.Gray;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }

        private void ToolButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag && Enum.TryParse<ToolType>(tag, out var selectedTool))
            {
                ToolSelected?.Invoke(selectedTool);
            }
        }

        private void FrmToolBox_Move(object sender, EventArgs e)
        {
            if (boundsPanel == null || isDocked)
                return;

            Rectangle panelScreen = boundsPanel.RectangleToScreen(boundsPanel.ClientRectangle);

            int newX = Math.Max(panelScreen.Left, Math.Min(this.Left, panelScreen.Right - this.Width));
            int newY = Math.Max(panelScreen.Top, Math.Min(this.Top, panelScreen.Bottom - this.Height));

            if (this.Left != newX || this.Top != newY)
            {
                this.Location = new Point(newX, newY);
            }

            int snapThreshold = 20;

            bool nearLeft = Math.Abs(this.Left - panelScreen.Left) <= snapThreshold;
            bool nearRight = Math.Abs(this.Right - panelScreen.Right) <= snapThreshold;
            bool nearTop = Math.Abs(this.Top - panelScreen.Top) <= snapThreshold;

            if (nearLeft || nearRight || nearTop)
            {
                int snapX = this.Left;
                int snapY = this.Top;

                if (nearLeft)
                    snapX = panelScreen.Left + 10;

                if (nearRight)
                    snapX = panelScreen.Right - this.Width - 10;

                if (nearTop)
                    snapY = panelScreen.Top + 10;

                this.Location = new Point(snapX, snapY);
            }
        }

        private void pnlVorgroundColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                dlg.Color = ForegroundColor;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    ForegroundColor = dlg.Color;
                    pnlVorgroundColor.BackColor = dlg.Color;
                }
            }
        }

        private void pnlBackgroundColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                dlg.Color = BackgroundColor;
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    BackgroundColor = dlg.Color;
                    pnlBackgroundColor.BackColor = dlg.Color;
                }
            }
        }



        private void pnlBackgroundColor_Paint(object sender, PaintEventArgs e) { }
        private void pnlVorgroundColor_Paint(object sender, PaintEventArgs e) { }

        private void btnText_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag && Enum.TryParse<ToolType>(tag, out var selectedTool))
            {
                MessageBox.Show("Tool geklickt: " + selectedTool); // Debug-Hinweis
                ToolSelected?.Invoke(selectedTool);
            }
        }
    }
}
