using System.Windows.Forms;

namespace ImageWiz
{
    partial class frmSaveForWeb
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pbOriginal = new System.Windows.Forms.PictureBox();
            this.pbOptimized = new System.Windows.Forms.PictureBox();
            this.cbFormat = new System.Windows.Forms.ComboBox();
            this.trackQuality = new System.Windows.Forms.TrackBar();
            this.lblOriginalSize = new System.Windows.Forms.Label();
            this.lblOptimizedSize = new System.Windows.Forms.Label();
            this.lblQuality = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.chkResize = new System.Windows.Forms.CheckBox();
            this.nudWidth = new System.Windows.Forms.NumericUpDown();
            this.nudHeight = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnHandTool = new System.Windows.Forms.Button();
            this.panelOriginal = new System.Windows.Forms.Panel();
            this.panelOptimized = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbOptimized)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackQuality)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panelOriginal.SuspendLayout();
            this.panelOptimized.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbOriginal
            // 
            this.pbOriginal.Location = new System.Drawing.Point(0, 0);
            this.pbOriginal.Name = "pbOriginal";
            this.pbOriginal.Size = new System.Drawing.Size(572, 442);
            this.pbOriginal.TabIndex = 0;
            this.pbOriginal.TabStop = false;
            // 
            // pbOptimized
            // 
            this.pbOptimized.Location = new System.Drawing.Point(0, 0);
            this.pbOptimized.Name = "pbOptimized";
            this.pbOptimized.Size = new System.Drawing.Size(572, 442);
            this.pbOptimized.TabIndex = 1;
            this.pbOptimized.TabStop = false;
            // 
            // cbFormat
            // 
            this.cbFormat.FormattingEnabled = true;
            this.cbFormat.Location = new System.Drawing.Point(1457, 78);
            this.cbFormat.Name = "cbFormat";
            this.cbFormat.Size = new System.Drawing.Size(121, 21);
            this.cbFormat.TabIndex = 2;
            // 
            // trackQuality
            // 
            this.trackQuality.Location = new System.Drawing.Point(1300, 130);
            this.trackQuality.Name = "trackQuality";
            this.trackQuality.Size = new System.Drawing.Size(121, 45);
            this.trackQuality.TabIndex = 3;
            // 
            // lblOriginalSize
            // 
            this.lblOriginalSize.AutoSize = true;
            this.lblOriginalSize.Location = new System.Drawing.Point(12, 533);
            this.lblOriginalSize.Name = "lblOriginalSize";
            this.lblOriginalSize.Size = new System.Drawing.Size(65, 13);
            this.lblOriginalSize.TabIndex = 4;
            this.lblOriginalSize.Text = "Original Size";
            // 
            // lblOptimizedSize
            // 
            this.lblOptimizedSize.AutoSize = true;
            this.lblOptimizedSize.Location = new System.Drawing.Point(665, 533);
            this.lblOptimizedSize.Name = "lblOptimizedSize";
            this.lblOptimizedSize.Size = new System.Drawing.Size(76, 13);
            this.lblOptimizedSize.TabIndex = 5;
            this.lblOptimizedSize.Text = "Optimized Size";
            // 
            // lblQuality
            // 
            this.lblQuality.AutoSize = true;
            this.lblQuality.Location = new System.Drawing.Point(1462, 130);
            this.lblQuality.Name = "lblQuality";
            this.lblQuality.Size = new System.Drawing.Size(42, 13);
            this.lblQuality.TabIndex = 6;
            this.lblQuality.Text = "Quality:";
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnExport.Location = new System.Drawing.Point(1436, 416);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(148, 88);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(1284, 416);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(137, 88);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(104, 16);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(291, 20);
            this.txtFileName.TabIndex = 9;
            // 
            // chkResize
            // 
            this.chkResize.AutoSize = true;
            this.chkResize.Location = new System.Drawing.Point(11, 99);
            this.chkResize.Name = "chkResize";
            this.chkResize.Size = new System.Drawing.Size(83, 24);
            this.chkResize.TabIndex = 10;
            this.chkResize.Text = "Resize";
            this.chkResize.UseVisualStyleBackColor = true;
            // 
            // nudWidth
            // 
            this.nudWidth.Location = new System.Drawing.Point(157, 25);
            this.nudWidth.Name = "nudWidth";
            this.nudWidth.Size = new System.Drawing.Size(120, 26);
            this.nudWidth.TabIndex = 11;
            // 
            // nudHeight
            // 
            this.nudHeight.Location = new System.Drawing.Point(157, 57);
            this.nudHeight.Name = "nudHeight";
            this.nudHeight.Size = new System.Drawing.Size(120, 26);
            this.nudHeight.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1376, 81);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Format: ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.chkResize);
            this.groupBox1.Controls.Add(this.nudWidth);
            this.groupBox1.Controls.Add(this.nudHeight);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(1301, 181);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(283, 129);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "Width";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 20);
            this.label2.TabIndex = 13;
            this.label2.Text = "Height";
            // 
            // btnHandTool
            // 
            this.btnHandTool.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHandTool.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnHandTool.Location = new System.Drawing.Point(602, 68);
            this.btnHandTool.Name = "btnHandTool";
            this.btnHandTool.Size = new System.Drawing.Size(44, 44);
            this.btnHandTool.TabIndex = 15;
            this.btnHandTool.Tag = "Hand";
            this.btnHandTool.Text = "🖐️";
            this.btnHandTool.UseVisualStyleBackColor = true;
            this.btnHandTool.Click += new System.EventHandler(this.btnHandTool_Click);
            // 
            // panelOriginal
            // 
            this.panelOriginal.AutoScroll = true;
            this.panelOriginal.Controls.Add(this.pbOriginal);
            this.panelOriginal.Location = new System.Drawing.Point(12, 65);
            this.panelOriginal.Name = "panelOriginal";
            this.panelOriginal.Size = new System.Drawing.Size(578, 448);
            this.panelOriginal.TabIndex = 16;
            // 
            // panelOptimized
            // 
            this.panelOptimized.AutoScroll = true;
            this.panelOptimized.Controls.Add(this.pbOptimized);
            this.panelOptimized.Location = new System.Drawing.Point(665, 62);
            this.panelOptimized.Name = "panelOptimized";
            this.panelOptimized.Size = new System.Drawing.Size(578, 448);
            this.panelOptimized.TabIndex = 17;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "Dateiname";
            // 
            // frmSaveForWeb
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1625, 578);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panelOptimized);
            this.Controls.Add(this.panelOriginal);
            this.Controls.Add(this.btnHandTool);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.lblQuality);
            this.Controls.Add(this.lblOptimizedSize);
            this.Controls.Add(this.lblOriginalSize);
            this.Controls.Add(this.trackQuality);
            this.Controls.Add(this.cbFormat);
            this.Name = "frmSaveForWeb";
            this.Text = "frmSaveForWeb";
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbOptimized)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackQuality)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelOriginal.ResumeLayout(false);
            this.panelOptimized.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbOriginal;
        private System.Windows.Forms.PictureBox pbOptimized;
        private System.Windows.Forms.ComboBox cbFormat;
        private System.Windows.Forms.TrackBar trackQuality;
        private System.Windows.Forms.Label lblOriginalSize;
        private System.Windows.Forms.Label lblOptimizedSize;
        private System.Windows.Forms.Label lblQuality;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.CheckBox chkResize;
        private System.Windows.Forms.NumericUpDown nudWidth;
        private System.Windows.Forms.NumericUpDown nudHeight;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnHandTool;
        private Panel panelOriginal;
        private Panel panelOptimized;
        private Label label4;
    }
}
