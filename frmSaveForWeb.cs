using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImageWiz
{
    public partial class frmSaveForWeb : Form
    {
        private Bitmap originalBmp;
        private Bitmap optimizedBmp;
        private bool isPanning = false;
        private Point mouseDownPos;

        public frmSaveForWeb(Bitmap bmp, string initialName = "Unbenannt")
        {
            InitializeComponent();

            originalBmp = bmp;
            pbOriginal.Image = originalBmp;
            pbOriginal.SizeMode = PictureBoxSizeMode.Normal;
            pbOriginal.Size = originalBmp.Size;
            pbOriginal.Location = new Point(0, 0);
            pbOriginal.Dock = DockStyle.None;

            pbOptimized.SizeMode = PictureBoxSizeMode.Normal;
            pbOptimized.Dock = DockStyle.None;

            lblOriginalSize.Text = "Original: " + GetFileSize(originalBmp, ImageFormat.Png) + " KB";

            cbFormat.Items.Add("JPG");
            cbFormat.Items.Add("PNG");
            cbFormat.Items.Add("BMP");
            cbFormat.SelectedIndex = 0;

            trackQuality.Minimum = 0;
            trackQuality.Maximum = 100;
            trackQuality.Value = 80;
            lblQuality.Text = "Qualität: 80%";

            nudWidth.Maximum = 32767;
            nudHeight.Maximum = 32767;

            trackQuality.Scroll += TrackQuality_Scroll;
            chkResize.CheckedChanged += ChkResize_CheckedChanged;
            btnExport.Click += BtnExport_Click;
            btnCancel.Click += BtnCancel_Click;

            pbOriginal.MouseDown += pb_MouseDown;
            pbOriginal.MouseMove += pb_MouseMove;
            pbOriginal.MouseUp += pb_MouseUp;

            pbOptimized.MouseDown += pb_MouseDown;
            pbOptimized.MouseMove += pb_MouseMove;
            pbOptimized.MouseUp += pb_MouseUp;

            AddZoomContextMenus();

            txtFileName.Text = initialName;

            UpdatePreview();
        }

        private void AddZoomContextMenus()
        {
            ContextMenuStrip cmsOriginal = new ContextMenuStrip();
            cmsOriginal.Items.Add("25%", null, (s, e) => SetZoom(pbOriginal, 0.25f));
            cmsOriginal.Items.Add("50%", null, (s, e) => SetZoom(pbOriginal, 0.5f));
            cmsOriginal.Items.Add("75%", null, (s, e) => SetZoom(pbOriginal, 0.75f));
            cmsOriginal.Items.Add("100%", null, (s, e) => SetZoom(pbOriginal, 1f));
            pbOriginal.ContextMenuStrip = cmsOriginal;

            ContextMenuStrip cmsOptimized = new ContextMenuStrip();
            cmsOptimized.Items.Add("25%", null, (s, e) => SetZoom(pbOptimized, 0.25f));
            cmsOptimized.Items.Add("50%", null, (s, e) => SetZoom(pbOptimized, 0.5f));
            cmsOptimized.Items.Add("75%", null, (s, e) => SetZoom(pbOptimized, 0.75f));
            cmsOptimized.Items.Add("100%", null, (s, e) => SetZoom(pbOptimized, 1f));
            pbOptimized.ContextMenuStrip = cmsOptimized;
        }

        private void SetZoom(PictureBox pb, float factor)
        {
            if (pb.Image == null) return;

            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Dock = DockStyle.None;
            pb.Size = new Size((int)(pb.Image.Width * factor), (int)(pb.Image.Height * factor));
            pb.Location = new Point(0, 0);
        }

        private void pb_MouseDown(object sender, MouseEventArgs e)
        {
            if (isPanning && e.Button == MouseButtons.Left)
            {
                mouseDownPos = e.Location;
            }
        }

        private void pb_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPanning && e.Button == MouseButtons.Left)
            {
                var panel = ((PictureBox)sender).Parent as Panel;

                int dx = e.Location.X - mouseDownPos.X;
                int dy = e.Location.Y - mouseDownPos.Y;

                int newH = Math.Max(0, Math.Min(panel.HorizontalScroll.Maximum, panel.HorizontalScroll.Value - dx));
                int newV = Math.Max(0, Math.Min(panel.VerticalScroll.Maximum, panel.VerticalScroll.Value - dy));

                panel.HorizontalScroll.Value = newH;
                panel.VerticalScroll.Value = newV;

                panel.PerformLayout();
            }
        }

        private void pb_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isPanning)
            {
                isPanning = false;
                Cursor = Cursors.Default;
                btnHandTool.BackColor = SystemColors.Control;
            }
        }

        private void btnHandTool_Click(object sender, EventArgs e)
        {
            isPanning = !isPanning;
            Cursor = isPanning ? Cursors.Hand : Cursors.Default;
            btnHandTool.BackColor = isPanning ? Color.LightGray : SystemColors.Control;
        }

        private void TrackQuality_Scroll(object sender, EventArgs e)
        {
            lblQuality.Text = "Qualität: " + trackQuality.Value + "%";
            UpdatePreview();
        }

        private void ChkResize_CheckedChanged(object sender, EventArgs e)
        {
            nudWidth.Enabled = chkResize.Checked;
            nudHeight.Enabled = chkResize.Checked;
            if (chkResize.Checked)
            {
                nudWidth.Value = originalBmp.Width;
                nudHeight.Value = originalBmp.Height;
            }
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            Bitmap tempBmp = new Bitmap(originalBmp);

            if (chkResize.Checked)
            {
                tempBmp = new Bitmap(tempBmp, (int)nudWidth.Value, (int)nudHeight.Value);
            }

            string formatStr = cbFormat.SelectedItem.ToString();
            ImageFormat format = GetImageFormat(formatStr);
            int quality = trackQuality.Value;

            long optimizedSizeKB = 0;
            Bitmap newOptimized = null;

            using (MemoryStream ms = new MemoryStream())
            {
                if (formatStr == "JPG")
                {
                    var encoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    var encoderParams = new EncoderParameters(1);
                    encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, quality);
                    tempBmp.Save(ms, encoder, encoderParams);
                }
                else
                {
                    tempBmp.Save(ms, format);
                }

                ms.Position = 0;
                using (var temp = new Bitmap(ms))
                {
                    newOptimized = new Bitmap(temp);
                }

                optimizedSizeKB = ms.Length / 1024;
            }

            optimizedBmp?.Dispose();
            optimizedBmp = newOptimized;

            if (optimizedBmp != null)
            {
                pbOptimized.Image = optimizedBmp;
                pbOptimized.Size = optimizedBmp.Size;
                pbOptimized.Location = new Point(0, 0);
                pbOptimized.SizeMode = PictureBoxSizeMode.Normal;
                pbOptimized.Dock = DockStyle.None;
            }

            lblOptimizedSize.Text = "Optimiert: " + optimizedSizeKB + " KB";

            tempBmp.Dispose();
        }

        private ImageFormat GetImageFormat(string formatStr)
        {
            switch (formatStr)
            {
                case "JPG": return ImageFormat.Jpeg;
                case "PNG": return ImageFormat.Png;
                case "BMP": return ImageFormat.Bmp;
                default: return ImageFormat.Jpeg;
            }
        }

        private long GetFileSize(Bitmap bmp, ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, format);
                return ms.Length / 1024;
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            UpdatePreview();

            if (optimizedBmp == null)
            {
                MessageBox.Show("Es wurde kein optimiertes Bild generiert.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string fileName = string.IsNullOrWhiteSpace(txtFileName.Text) ? "Unbenannt" : txtFileName.Text;
            string extension = cbFormat.SelectedItem.ToString().ToLower();

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = $"{cbFormat.SelectedItem} Datei|*.{extension}";
                saveDialog.Title = "Save for Web";
                saveDialog.FileName = fileName;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string fullPath = saveDialog.FileName;
                    if (!fullPath.EndsWith("." + extension, StringComparison.OrdinalIgnoreCase))
                    {
                        fullPath += "." + extension;
                    }

                    ImageFormat format = GetImageFormat(cbFormat.SelectedItem.ToString());
                    int quality = trackQuality.Value;

                    try
                    {
                        if (extension == "jpg")
                        {
                            var encoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                            var encoderParams = new EncoderParameters(1);
                            encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, quality);
                            optimizedBmp.Save(fullPath, encoder, encoderParams);
                        }
                        else
                        {
                            optimizedBmp.Save(fullPath, format);
                        }

                        MessageBox.Show("Bild exportiert.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Export: " + ex.Message, "Export-Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        optimizedBmp?.Dispose();
                        originalBmp?.Dispose();
                    }
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}