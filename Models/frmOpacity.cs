using System;
using System.Drawing;
using System.Windows.Forms;

namespace ImageWiz
{
    public partial class frmOpacity : Form
    {
        public int SelectedOpacity => trackBar1.Value;

        public frmOpacity(int currentOpacity)
        {
            InitUI(); // <-- Muss zuerst kommen!
            this.Text = "Transparenz einstellen";

            trackBar1.Minimum = 0;
            trackBar1.Maximum = 100;
            trackBar1.TickFrequency = 10;
            trackBar1.Value = currentOpacity;
            label1.Text = $"Transparenz: {trackBar1.Value}%";

            trackBar1.Scroll += (s, e) =>
            {
                label1.Text = $"Transparenz: {trackBar1.Value}%";
            };
        }


        private Label label1;
        private TrackBar trackBar1;
        private Button btnOK;
        private Button btnCancel;

        private void InitUI()
        {
            this.label1 = new Label();
            this.trackBar1 = new TrackBar();
            this.btnOK = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Label
            this.label1.AutoSize = true;
            this.label1.Location = new Point(12, 9);
            this.label1.Size = new Size(100, 23);

            // TrackBar
            this.trackBar1.Location = new Point(12, 35);
            this.trackBar1.Size = new Size(260, 45);

            // OK Button
            this.btnOK.Text = "OK";
            this.btnOK.Location = new Point(116, 85);
            this.btnOK.DialogResult = DialogResult.OK;

            // Cancel Button
            this.btnCancel.Text = "Abbrechen";
            this.btnCancel.Location = new Point(197, 85);
            this.btnCancel.DialogResult = DialogResult.Cancel;

            // Form
            this.ClientSize = new Size(284, 130);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.trackBar1);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
