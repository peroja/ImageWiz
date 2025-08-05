

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ImageWiz
{
    public partial class frmSettings : Form
    {
        private Panel panelTabs;
        private Panel panelContent;

        public frmSettings()
        {
            InitializeComponent();
            InitUI();
        }

        private void InitUI()
        {
            this.Text = "Einstellungen";
            this.Size = new Size(1000, 700);

            // Linkes Tab-Panel
            panelTabs = new Panel
            {
                Dock = DockStyle.Left,
                Width = 150,
                BackColor = Color.FromArgb(60, 60, 60)
            };
            this.Controls.Add(panelTabs);

            // Rechter Inhaltsbereich (ohne globale Font-Einstellung)
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            this.Controls.Add(panelContent);

            // Tabs hinzufügen
            AddTabButton("Erscheinungsbild", ShowAppearanceSettings);
            AddTabButton("Allgemein", ShowGeneralSettings);
            AddTabButton("Werkzeuge", ShowToolSettings);

            // Default: erster Tab aktiv
            ShowAppearanceSettings();
        }

        private void AddTabButton(string title, Action onClick)
        {
            Button btn = new Button
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(80, 80, 80),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) =>
            {
                foreach (Control ctrl in panelTabs.Controls)
                    if (ctrl is Button) ctrl.BackColor = Color.FromArgb(80, 80, 80);

                btn.BackColor = Color.FromArgb(100, 100, 100);
                onClick();
            };

            panelTabs.Controls.Add(btn);
            panelTabs.Controls.SetChildIndex(btn, 0);
        }

        private void ShowAppearanceSettings()
        {
            panelContent.Controls.Clear();

            Label lbl = new Label
            {
                Text = "Transparenz-Raster Graustufe",
                AutoSize = true,
                Location = new Point(160, 20),
                Font = new Font("Segoe UI", 20, FontStyle.Regular)
            };
            panelContent.Controls.Add(lbl);

            // Vorschau-Panel
            Panel previewPanel = new Panel
            {
                Size = new Size(100, 100),
                Location = new Point(170, 100),
                BorderStyle = BorderStyle.FixedSingle
            };
            panelContent.Controls.Add(previewPanel);

            // gespeicherter Wert (clamped für Sicherheit)
            int savedValue = Math.Max(0, Math.Min(Properties.Settings.Default.CheckerGrayValue, 255));

            // Slider
            TrackBar slider = new TrackBar
            {
                Minimum = 0,
                Maximum = 255,
                Value = savedValue,
                TickFrequency = 10,
                LargeChange = 20,
                Width = 200,
                Location = new Point(300, 180)
            };
            panelContent.Controls.Add(slider);

            slider.Scroll += (s, e) =>
            {
                DrawCheckerboardPreview(previewPanel, slider.Value);
            };

            // Speichern-Button
            Button btnSave = new Button
            {
                Text = "Speichern",
                Location = new Point(850, 600),
                Width = 100,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
            btnSave.Click += (s, e) =>
            {
                // Clamp Value vor Speichern
                int clampedValue = Math.Max(0, Math.Min(slider.Value, 255));
                Properties.Settings.Default.CheckerGrayValue = clampedValue;
                Properties.Settings.Default.Save();
                MessageBox.Show("Einstellung gespeichert.");
            };
            panelContent.Controls.Add(btnSave);

            // Init Vorschau
            DrawCheckerboardPreview(previewPanel, savedValue);
        }

        private void DrawCheckerboardPreview(Control target, int gray)
        {
            // Clamp gray für Sicherheit
            gray = Math.Max(0, Math.Min(gray, 255));

            int tile = Form1.CheckerTileSize;
            Bitmap bmp = new Bitmap(target.Width, target.Height);
            Color c1 = Color.FromArgb(gray, gray, gray);
            Color c2 = Color.FromArgb(gray / 2, gray / 2, gray / 2);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                for (int y = 0; y < bmp.Height; y += tile)
                {
                    for (int x = 0; x < bmp.Width; x += tile)
                    {
                        bool dark = ((x / tile) + (y / tile)) % 2 == 0;
                        using (Brush b = new SolidBrush(dark ? c2 : c1))
                        {
                            g.FillRectangle(b, x, y, tile, tile);
                        }
                    }
                }
            }

            target.BackgroundImage = bmp;
            target.BackgroundImageLayout = ImageLayout.Tile;
        }

        private void ShowGeneralSettings()
        {
            panelContent.Controls.Clear();

            Label lbl = new Label
            {
                Text = "Allgemeine Einstellungen",
                AutoSize = true,
                Location = new Point(200, 60),
                Font = new Font("Segoe UI", 20, FontStyle.Regular)
            };
            panelContent.Controls.Add(lbl);
        }

        private void ShowToolSettings()
        {
            panelContent.Controls.Clear();

            Label lbl = new Label
            {
                Text = "Werkzeug-bezogene Einstellungen",
                AutoSize = true,
                Location = new Point(200, 20),
                Font = new Font("Segoe UI", 20, FontStyle.Regular)
            };
            panelContent.Controls.Add(lbl);

            // Label für Ruler
            Label lblRuler = new Label
            {
                Text = "Ruler-Einstellungen:",
                Location = new Point(200, 80),
                Size = new Size(150, 30)
            };
            panelContent.Controls.Add(lblRuler);

            // ComboBox für Einheit
            ComboBox cbRuler = new ComboBox
            {
                Location = new Point(360, 80),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbRuler.Items.Add("Standard");
            cbRuler.Items.Add("Imperial");

            // Lade gespeicherte Einstellung
            string currentSetting = Properties.Settings.Default.RulerUnit;
            cbRuler.SelectedItem = string.IsNullOrEmpty(currentSetting) ? "Standard" : currentSetting;

            panelContent.Controls.Add(cbRuler);

            // Speichern-Button
            Button btnSave = new Button
            {
                Text = "Speichern",
                Location = new Point(850, 600),
                Width = 100,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
            btnSave.Click += (s, e) =>
            {
                if (cbRuler.SelectedItem != null)
                {
                    Properties.Settings.Default.RulerUnit = cbRuler.SelectedItem.ToString();
                    Properties.Settings.Default.Save();
                    MessageBox.Show("Einstellung gespeichert.");
                }
            };
            panelContent.Controls.Add(btnSave);
        }

    }
}