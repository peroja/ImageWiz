namespace ImageWiz
{
    partial class frmToolBox
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmToolBox));
            this.btnPointer = new System.Windows.Forms.Button();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnPen = new System.Windows.Forms.Button();
            this.btnEraser = new System.Windows.Forms.Button();
            this.btnMarque = new System.Windows.Forms.Button();
            this.btnPoligonLasso = new System.Windows.Forms.Button();
            this.btnFill = new System.Windows.Forms.Button();
            this.btnText = new System.Windows.Forms.Button();
            this.btnZoom = new System.Windows.Forms.Button();
            this.pnlBackgroundColor = new System.Windows.Forms.Panel();
            this.pnlVorgroundColor = new System.Windows.Forms.Panel();
            this.lblBC = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnPointer
            // 
            this.btnPointer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPointer.BackgroundImage")));
            this.btnPointer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPointer.Location = new System.Drawing.Point(12, 12);
            this.btnPointer.Name = "btnPointer";
            this.btnPointer.Size = new System.Drawing.Size(45, 45);
            this.btnPointer.TabIndex = 0;
            this.btnPointer.Tag = "Pointer";
            this.btnPointer.UseVisualStyleBackColor = true;
            // 
            // btnMove
            // 
            this.btnMove.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnMove.BackgroundImage")));
            this.btnMove.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMove.Location = new System.Drawing.Point(73, 12);
            this.btnMove.Name = "btnMove";
            this.btnMove.Size = new System.Drawing.Size(45, 45);
            this.btnMove.TabIndex = 1;
            this.btnMove.Tag = "Move";
            this.btnMove.UseVisualStyleBackColor = true;
            // 
            // btnPen
            // 
            this.btnPen.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPen.BackgroundImage")));
            this.btnPen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPen.Location = new System.Drawing.Point(12, 63);
            this.btnPen.Name = "btnPen";
            this.btnPen.Size = new System.Drawing.Size(45, 45);
            this.btnPen.TabIndex = 2;
            this.btnPen.Tag = "Pen";
            this.btnPen.UseVisualStyleBackColor = true;
            // 
            // btnEraser
            // 
            this.btnEraser.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnEraser.BackgroundImage")));
            this.btnEraser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEraser.Location = new System.Drawing.Point(73, 63);
            this.btnEraser.Name = "btnEraser";
            this.btnEraser.Size = new System.Drawing.Size(45, 45);
            this.btnEraser.TabIndex = 3;
            this.btnEraser.Tag = "Eraser";
            this.btnEraser.UseVisualStyleBackColor = true;
            // 
            // btnMarque
            // 
            this.btnMarque.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnMarque.BackgroundImage")));
            this.btnMarque.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMarque.Location = new System.Drawing.Point(12, 114);
            this.btnMarque.Name = "btnMarque";
            this.btnMarque.Size = new System.Drawing.Size(45, 45);
            this.btnMarque.TabIndex = 4;
            this.btnMarque.Tag = "Marque";
            this.btnMarque.UseVisualStyleBackColor = true;
            // 
            // btnPoligonLasso
            // 
            this.btnPoligonLasso.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPoligonLasso.BackgroundImage")));
            this.btnPoligonLasso.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPoligonLasso.Location = new System.Drawing.Point(73, 114);
            this.btnPoligonLasso.Name = "btnPoligonLasso";
            this.btnPoligonLasso.Size = new System.Drawing.Size(45, 45);
            this.btnPoligonLasso.TabIndex = 5;
            this.btnPoligonLasso.Tag = "PolygonLasso";
            this.btnPoligonLasso.UseVisualStyleBackColor = true;
            // 
            // btnFill
            // 
            this.btnFill.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnFill.BackgroundImage")));
            this.btnFill.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFill.Location = new System.Drawing.Point(12, 165);
            this.btnFill.Name = "btnFill";
            this.btnFill.Size = new System.Drawing.Size(45, 45);
            this.btnFill.TabIndex = 6;
            this.btnFill.Tag = "Filler";
            this.btnFill.UseVisualStyleBackColor = true;
            // 
            // btnText
            // 
            this.btnText.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnText.BackgroundImage")));
            this.btnText.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnText.Location = new System.Drawing.Point(73, 165);
            this.btnText.Name = "btnText";
            this.btnText.Size = new System.Drawing.Size(45, 45);
            this.btnText.TabIndex = 7;
            this.btnText.Tag = "Text";
            this.btnText.UseVisualStyleBackColor = true;
            this.btnText.Click += new System.EventHandler(this.btnText_Click);
            // 
            // btnZoom
            // 
            this.btnZoom.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnZoom.BackgroundImage")));
            this.btnZoom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnZoom.Location = new System.Drawing.Point(12, 216);
            this.btnZoom.Name = "btnZoom";
            this.btnZoom.Size = new System.Drawing.Size(45, 45);
            this.btnZoom.TabIndex = 8;
            this.btnZoom.Tag = "Zoom";
            this.btnZoom.UseVisualStyleBackColor = true;
            // 
            // pnlBackgroundColor
            // 
            this.pnlBackgroundColor.BackColor = System.Drawing.Color.Black;
            this.pnlBackgroundColor.Location = new System.Drawing.Point(75, 225);
            this.pnlBackgroundColor.Name = "pnlBackgroundColor";
            this.pnlBackgroundColor.Size = new System.Drawing.Size(25, 22);
            this.pnlBackgroundColor.TabIndex = 9;
            this.pnlBackgroundColor.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBackgroundColor_Paint);
            // 
            // pnlVorgroundColor
            // 
            this.pnlVorgroundColor.BackColor = System.Drawing.Color.White;
            this.pnlVorgroundColor.Location = new System.Drawing.Point(106, 224);
            this.pnlVorgroundColor.Name = "pnlVorgroundColor";
            this.pnlVorgroundColor.Size = new System.Drawing.Size(29, 23);
            this.pnlVorgroundColor.TabIndex = 10;
            this.pnlVorgroundColor.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlVorgroundColor_Paint);
            // 
            // lblBC
            // 
            this.lblBC.AutoSize = true;
            this.lblBC.Location = new System.Drawing.Point(70, 262);
            this.lblBC.Name = "lblBC";
            this.lblBC.Size = new System.Drawing.Size(22, 13);
            this.lblBC.TabIndex = 11;
            this.lblBC.Text = "BG";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(103, 262);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "VG";
            // 
            // frmToolBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(143, 284);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblBC);
            this.Controls.Add(this.pnlVorgroundColor);
            this.Controls.Add(this.pnlBackgroundColor);
            this.Controls.Add(this.btnZoom);
            this.Controls.Add(this.btnText);
            this.Controls.Add(this.btnFill);
            this.Controls.Add(this.btnPoligonLasso);
            this.Controls.Add(this.btnMarque);
            this.Controls.Add(this.btnEraser);
            this.Controls.Add(this.btnPen);
            this.Controls.Add(this.btnMove);
            this.Controls.Add(this.btnPointer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmToolBox";
            this.ShowIcon = false;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPointer;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnPen;
        private System.Windows.Forms.Button btnEraser;
        private System.Windows.Forms.Button btnMarque;
        private System.Windows.Forms.Button btnPoligonLasso;
        private System.Windows.Forms.Button btnFill;
        private System.Windows.Forms.Button btnText;
        private System.Windows.Forms.Button btnZoom;
        private System.Windows.Forms.Panel pnlBackgroundColor;
        private System.Windows.Forms.Panel pnlVorgroundColor;
        private System.Windows.Forms.Label lblBC;
        private System.Windows.Forms.Label label1;
    }
}