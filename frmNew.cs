
using System;
using System.Drawing;
using System.Windows.Forms;
using ImageWiz.Models;

namespace ImageWiz
{
    public partial class frmNew : Form
    {
        public Action<ImageProject, string> OnNewProjectCreated; // Erweitert: Übergibt auch Background-Option

        private Image clipboardImage = null;

        public frmNew()
        {
            InitializeComponent();
            ApplyDarkTheme();

            cbBackgroundContent.Items.Add("White");
            cbBackgroundContent.Items.Add("Black");
            cbBackgroundContent.Items.Add("Transparent");
            cbBackgroundContent.Items.Add("Toolbox Background");

            // Setze Auswahl aus gespeicherter Einstellung
            string savedBG = Properties.Settings.Default.DefaultBGContent;
            int index = cbBackgroundContent.Items.IndexOf(savedBG);
            cbBackgroundContent.SelectedIndex = index >= 0 ? index : 0;

            chkBGPref.Checked = Properties.Settings.Default.UseDefaultBG;

            cbFormatW.Items.Add("Pixels");
            cbFormatW.Items.Add("Inches");
            cbFormatW.SelectedIndex = 0;
            cbFormatH.Items.Add("Pixels");
            cbFormatH.Items.Add("Inches");
            cbFormatH.SelectedIndex = 0;

            comboBox1.Items.Add("Standard (800x600)");
            comboBox1.Items.Add("HD (1920x1080)");
            comboBox1.SelectedIndex = 0;

            if (Clipboard.ContainsImage())
            {
                clipboardImage = Clipboard.GetImage();
                txtWidth.Text = clipboardImage.Width.ToString();
                txtHeight.Text = clipboardImage.Height.ToString();
            }
        }

        private void ApplyDarkTheme()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.Gainsboro;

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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Preset gespeichert (Platzhalter)");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Preset gelöscht (Platzhalter)");
        }

        private void btnOK_Click_1(object sender, EventArgs e)
        {
            string imageName = string.IsNullOrWhiteSpace(txtName.Text) ? "Unbenannt" : txtName.Text;

            if (!int.TryParse(txtWidth.Text, out int width) || width <= 0 ||
                !int.TryParse(txtHeight.Text, out int height) || height <= 0)
            {
                MessageBox.Show("Bitte gültige Breite und Höhe angeben.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Checkbox-Status speichern
            if (chkBGPref.Checked)
            {
                Properties.Settings.Default.UseDefaultBG = true;
                Properties.Settings.Default.DefaultBGContent = cbBackgroundContent.SelectedItem.ToString();
                Properties.Settings.Default.Save();
            }

            // Entfernt: Bitmap bmp hier erstellen – Wird nun in Form1.cs gehandhabt
            ImageProject project = new ImageProject(imageName, width, height);
            string backgroundOption = cbBackgroundContent.SelectedItem?.ToString() ?? "Transparent";
            OnNewProjectCreated?.Invoke(project, backgroundOption); // Übergabe an Form1
            this.Close();
        }
    }
}