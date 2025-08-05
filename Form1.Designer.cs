using System.Windows.Forms;

namespace ImageWiz
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newCtrlNToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveCtrlSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuSaveAll = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsCtrlAltSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveForWebCtrlAltWToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitCtrlF4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.undoCtrlZToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sTepForwardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stepBackwardCtrlAltZToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cutCtrlXToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyCtrlCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteCtrlVToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adjustmentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.brightnessContrastToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.levelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.curvesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exposureToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageSizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageRotationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flipHorizontallyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flipVerticallyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.layerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.layerToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.layerFromBackgroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.layerFromCopyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.layerFromCutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.arrangeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bringToFrontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bringForwardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bringToBackToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bringBackwardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mergeDownToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mergeVisibleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flattenImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showHideLayersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showHideToolboxToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.infoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.infoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolOptionsPanel = new System.Windows.Forms.Panel();
            this.lblSaveCursor = new System.Windows.Forms.Label();
            this.lblY = new System.Windows.Forms.Label();
            this.lblX = new System.Windows.Forms.Label();
            this.txtCoordY = new System.Windows.Forms.TextBox();
            this.txtCoordX = new System.Windows.Forms.TextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panelLayerContainer = new System.Windows.Forms.Panel();
            this.layerTabControl = new System.Windows.Forms.TabControl();
            this.tabAdjustments = new System.Windows.Forms.TabPage();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.menuStrip1.SuspendLayout();
            this.toolOptionsPanel.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.layerTabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.imageToolStripMenuItem,
            this.layerToolStripMenuItem,
            this.filterToolStripMenuItem,
            this.toolStripMenuItem1,
            this.showToolStripMenuItem,
            this.infoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1832, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newCtrlNToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveCtrlSToolStripMenuItem,
            this.toolStripMenuSaveAll,
            this.saveAsCtrlAltSToolStripMenuItem,
            this.saveForWebCtrlAltWToolStripMenuItem,
            this.exitCtrlF4ToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newCtrlNToolStripMenuItem
            // 
            this.newCtrlNToolStripMenuItem.Name = "newCtrlNToolStripMenuItem";
            this.newCtrlNToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newCtrlNToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.newCtrlNToolStripMenuItem.Text = "New (Ctrl+N)";
            this.newCtrlNToolStripMenuItem.Click += new System.EventHandler(this.newCtrlNToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.openToolStripMenuItem.Text = "Open (Ctrl+O)";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveCtrlSToolStripMenuItem
            // 
            this.saveCtrlSToolStripMenuItem.Name = "saveCtrlSToolStripMenuItem";
            this.saveCtrlSToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveCtrlSToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.saveCtrlSToolStripMenuItem.Text = "Save (Ctrl+S)";
            this.saveCtrlSToolStripMenuItem.Click += new System.EventHandler(this.saveCtrlSToolStripMenuItem_Click);
            // 
            // toolStripMenuSaveAll
            // 
            this.toolStripMenuSaveAll.Name = "toolStripMenuSaveAll";
            this.toolStripMenuSaveAll.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.toolStripMenuSaveAll.Size = new System.Drawing.Size(285, 22);
            this.toolStripMenuSaveAll.Text = "Save All";
            this.toolStripMenuSaveAll.Click += new System.EventHandler(this.toolStripMenuSaveAll_Click);
            // 
            // saveAsCtrlAltSToolStripMenuItem
            // 
            this.saveAsCtrlAltSToolStripMenuItem.Name = "saveAsCtrlAltSToolStripMenuItem";
            this.saveAsCtrlAltSToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt) 
            | System.Windows.Forms.Keys.S)));
            this.saveAsCtrlAltSToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.saveAsCtrlAltSToolStripMenuItem.Text = "Save As... (Ctrl+Alt+S)";
            this.saveAsCtrlAltSToolStripMenuItem.Click += new System.EventHandler(this.saveAsCtrlAltSToolStripMenuItem_Click);
            // 
            // saveForWebCtrlAltWToolStripMenuItem
            // 
            this.saveForWebCtrlAltWToolStripMenuItem.Name = "saveForWebCtrlAltWToolStripMenuItem";
            this.saveForWebCtrlAltWToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt) 
            | System.Windows.Forms.Keys.W)));
            this.saveForWebCtrlAltWToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.saveForWebCtrlAltWToolStripMenuItem.Text = "Save for Web (Ctrl+Alt+W)";
            this.saveForWebCtrlAltWToolStripMenuItem.Click += new System.EventHandler(this.saveForWebCtrlAltWToolStripMenuItem_Click_1);
            // 
            // exitCtrlF4ToolStripMenuItem
            // 
            this.exitCtrlF4ToolStripMenuItem.Name = "exitCtrlF4ToolStripMenuItem";
            this.exitCtrlF4ToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F4)));
            this.exitCtrlF4ToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.exitCtrlF4ToolStripMenuItem.Text = "Exit (Ctrl+ F4)";
            this.exitCtrlF4ToolStripMenuItem.Click += new System.EventHandler(this.exitCtrlF4ToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.undoCtrlZToolStripMenuItem,
            this.sTepForwardToolStripMenuItem,
            this.stepBackwardCtrlAltZToolStripMenuItem,
            this.cutCtrlXToolStripMenuItem,
            this.copyCtrlCToolStripMenuItem,
            this.pasteCtrlVToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // undoCtrlZToolStripMenuItem
            // 
            this.undoCtrlZToolStripMenuItem.Name = "undoCtrlZToolStripMenuItem";
            this.undoCtrlZToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.undoCtrlZToolStripMenuItem.Text = "Undo (Ctrl+Z)";
            // 
            // sTepForwardToolStripMenuItem
            // 
            this.sTepForwardToolStripMenuItem.Name = "sTepForwardToolStripMenuItem";
            this.sTepForwardToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.sTepForwardToolStripMenuItem.Text = "Step Forward (Shift+Ctrl+Z)";
            // 
            // stepBackwardCtrlAltZToolStripMenuItem
            // 
            this.stepBackwardCtrlAltZToolStripMenuItem.Name = "stepBackwardCtrlAltZToolStripMenuItem";
            this.stepBackwardCtrlAltZToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.stepBackwardCtrlAltZToolStripMenuItem.Text = "Step Backward (Ctrl+Alt+Z)";
            // 
            // cutCtrlXToolStripMenuItem
            // 
            this.cutCtrlXToolStripMenuItem.Name = "cutCtrlXToolStripMenuItem";
            this.cutCtrlXToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.cutCtrlXToolStripMenuItem.Text = "Cut (Ctrl+X)";
            // 
            // copyCtrlCToolStripMenuItem
            // 
            this.copyCtrlCToolStripMenuItem.Name = "copyCtrlCToolStripMenuItem";
            this.copyCtrlCToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.copyCtrlCToolStripMenuItem.Text = "Copy (Ctrl+C)";
            // 
            // pasteCtrlVToolStripMenuItem
            // 
            this.pasteCtrlVToolStripMenuItem.Name = "pasteCtrlVToolStripMenuItem";
            this.pasteCtrlVToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.pasteCtrlVToolStripMenuItem.Text = "Paste (Ctrl+V)";
            // 
            // imageToolStripMenuItem
            // 
            this.imageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adjustmentsToolStripMenuItem,
            this.imageSizeToolStripMenuItem,
            this.imageRotationToolStripMenuItem,
            this.flipHorizontallyToolStripMenuItem,
            this.flipVerticallyToolStripMenuItem});
            this.imageToolStripMenuItem.Name = "imageToolStripMenuItem";
            this.imageToolStripMenuItem.Size = new System.Drawing.Size(52, 20);
            this.imageToolStripMenuItem.Text = "Image";
            // 
            // adjustmentsToolStripMenuItem
            // 
            this.adjustmentsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.brightnessContrastToolStripMenuItem,
            this.levelsToolStripMenuItem,
            this.curvesToolStripMenuItem,
            this.exposureToolStripMenuItem});
            this.adjustmentsToolStripMenuItem.Name = "adjustmentsToolStripMenuItem";
            this.adjustmentsToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.adjustmentsToolStripMenuItem.Text = "Adjustments";
            // 
            // brightnessContrastToolStripMenuItem
            // 
            this.brightnessContrastToolStripMenuItem.Name = "brightnessContrastToolStripMenuItem";
            this.brightnessContrastToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.brightnessContrastToolStripMenuItem.Text = "Brightness / Contrast";
            // 
            // levelsToolStripMenuItem
            // 
            this.levelsToolStripMenuItem.Name = "levelsToolStripMenuItem";
            this.levelsToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.levelsToolStripMenuItem.Text = "Levels";
            // 
            // curvesToolStripMenuItem
            // 
            this.curvesToolStripMenuItem.Name = "curvesToolStripMenuItem";
            this.curvesToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.curvesToolStripMenuItem.Text = "Curves";
            // 
            // exposureToolStripMenuItem
            // 
            this.exposureToolStripMenuItem.Name = "exposureToolStripMenuItem";
            this.exposureToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.exposureToolStripMenuItem.Text = "Exposure";
            // 
            // imageSizeToolStripMenuItem
            // 
            this.imageSizeToolStripMenuItem.Name = "imageSizeToolStripMenuItem";
            this.imageSizeToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.imageSizeToolStripMenuItem.Text = "Image Size";
            // 
            // imageRotationToolStripMenuItem
            // 
            this.imageRotationToolStripMenuItem.Name = "imageRotationToolStripMenuItem";
            this.imageRotationToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.imageRotationToolStripMenuItem.Text = "Image Rotation";
            // 
            // flipHorizontallyToolStripMenuItem
            // 
            this.flipHorizontallyToolStripMenuItem.Name = "flipHorizontallyToolStripMenuItem";
            this.flipHorizontallyToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.flipHorizontallyToolStripMenuItem.Text = "Flip Horizontally";
            // 
            // flipVerticallyToolStripMenuItem
            // 
            this.flipVerticallyToolStripMenuItem.Name = "flipVerticallyToolStripMenuItem";
            this.flipVerticallyToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.flipVerticallyToolStripMenuItem.Text = "Flip Vertically";
            // 
            // layerToolStripMenuItem
            // 
            this.layerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.layerToolStripMenuItem1,
            this.arrangeToolStripMenuItem,
            this.mergeDownToolStripMenuItem,
            this.mergeVisibleToolStripMenuItem,
            this.flattenImageToolStripMenuItem});
            this.layerToolStripMenuItem.Name = "layerToolStripMenuItem";
            this.layerToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.layerToolStripMenuItem.Text = "Layer";
            // 
            // layerToolStripMenuItem1
            // 
            this.layerToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.layerFromBackgroundToolStripMenuItem,
            this.toolStripSeparator1,
            this.layerFromCopyToolStripMenuItem,
            this.layerFromCutToolStripMenuItem});
            this.layerToolStripMenuItem1.Name = "layerToolStripMenuItem1";
            this.layerToolStripMenuItem1.Size = new System.Drawing.Size(146, 22);
            this.layerToolStripMenuItem1.Text = "New";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.newToolStripMenuItem.Text = "Layer";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // layerFromBackgroundToolStripMenuItem
            // 
            this.layerFromBackgroundToolStripMenuItem.Name = "layerFromBackgroundToolStripMenuItem";
            this.layerFromBackgroundToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.layerFromBackgroundToolStripMenuItem.Text = "Layer from Background";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(195, 6);
            // 
            // layerFromCopyToolStripMenuItem
            // 
            this.layerFromCopyToolStripMenuItem.Name = "layerFromCopyToolStripMenuItem";
            this.layerFromCopyToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.layerFromCopyToolStripMenuItem.Text = "Layer from Copy";
            // 
            // layerFromCutToolStripMenuItem
            // 
            this.layerFromCutToolStripMenuItem.Name = "layerFromCutToolStripMenuItem";
            this.layerFromCutToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.layerFromCutToolStripMenuItem.Text = "Layer from Cut";
            // 
            // arrangeToolStripMenuItem
            // 
            this.arrangeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bringToFrontToolStripMenuItem,
            this.bringForwardToolStripMenuItem,
            this.bringToBackToolStripMenuItem,
            this.bringBackwardToolStripMenuItem});
            this.arrangeToolStripMenuItem.Name = "arrangeToolStripMenuItem";
            this.arrangeToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.arrangeToolStripMenuItem.Text = "Arrange";
            // 
            // bringToFrontToolStripMenuItem
            // 
            this.bringToFrontToolStripMenuItem.Name = "bringToFrontToolStripMenuItem";
            this.bringToFrontToolStripMenuItem.Size = new System.Drawing.Size(156, 22);
            this.bringToFrontToolStripMenuItem.Text = "Bring to Front";
            // 
            // bringForwardToolStripMenuItem
            // 
            this.bringForwardToolStripMenuItem.Name = "bringForwardToolStripMenuItem";
            this.bringForwardToolStripMenuItem.Size = new System.Drawing.Size(156, 22);
            this.bringForwardToolStripMenuItem.Text = "Bring Forward";
            // 
            // bringToBackToolStripMenuItem
            // 
            this.bringToBackToolStripMenuItem.Name = "bringToBackToolStripMenuItem";
            this.bringToBackToolStripMenuItem.Size = new System.Drawing.Size(156, 22);
            this.bringToBackToolStripMenuItem.Text = "Bring to Back";
            // 
            // bringBackwardToolStripMenuItem
            // 
            this.bringBackwardToolStripMenuItem.Name = "bringBackwardToolStripMenuItem";
            this.bringBackwardToolStripMenuItem.Size = new System.Drawing.Size(156, 22);
            this.bringBackwardToolStripMenuItem.Text = "Bring Backward";
            // 
            // mergeDownToolStripMenuItem
            // 
            this.mergeDownToolStripMenuItem.Name = "mergeDownToolStripMenuItem";
            this.mergeDownToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.mergeDownToolStripMenuItem.Text = "Merge Down";
            // 
            // mergeVisibleToolStripMenuItem
            // 
            this.mergeVisibleToolStripMenuItem.Name = "mergeVisibleToolStripMenuItem";
            this.mergeVisibleToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.mergeVisibleToolStripMenuItem.Text = "Merge Visible";
            // 
            // flattenImageToolStripMenuItem
            // 
            this.flattenImageToolStripMenuItem.Name = "flattenImageToolStripMenuItem";
            this.flattenImageToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.flattenImageToolStripMenuItem.Text = "Flatten Image";
            // 
            // filterToolStripMenuItem
            // 
            this.filterToolStripMenuItem.Name = "filterToolStripMenuItem";
            this.filterToolStripMenuItem.Size = new System.Drawing.Size(45, 20);
            this.filterToolStripMenuItem.Text = "Filter";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingsToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(61, 20);
            this.toolStripMenuItem1.Text = "Options";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.settingsToolStripMenuItem.Text = "Settings";
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showHideLayersToolStripMenuItem,
            this.showHideToolboxToolStripMenuItem});
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.showToolStripMenuItem.Text = "Show";
            // 
            // showHideLayersToolStripMenuItem
            // 
            this.showHideLayersToolStripMenuItem.Name = "showHideLayersToolStripMenuItem";
            this.showHideLayersToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.showHideLayersToolStripMenuItem.Text = "Show/Hide Layers";
            this.showHideLayersToolStripMenuItem.Click += new System.EventHandler(this.showHideLayersToolStripMenuItem_Click);
            // 
            // showHideToolboxToolStripMenuItem
            // 
            this.showHideToolboxToolStripMenuItem.Name = "showHideToolboxToolStripMenuItem";
            this.showHideToolboxToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.showHideToolboxToolStripMenuItem.Text = "Show/Hide Toolbox";
            this.showHideToolboxToolStripMenuItem.Click += new System.EventHandler(this.showHideToolboxToolStripMenuItem_Click);
            // 
            // infoToolStripMenuItem
            // 
            this.infoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.infoToolStripMenuItem1});
            this.infoToolStripMenuItem.Name = "infoToolStripMenuItem";
            this.infoToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.infoToolStripMenuItem.Text = "Info";
            // 
            // infoToolStripMenuItem1
            // 
            this.infoToolStripMenuItem1.Name = "infoToolStripMenuItem1";
            this.infoToolStripMenuItem1.Size = new System.Drawing.Size(95, 22);
            this.infoToolStripMenuItem1.Text = "Info";
            // 
            // toolOptionsPanel
            // 
            this.toolOptionsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.toolOptionsPanel.Controls.Add(this.lblSaveCursor);
            this.toolOptionsPanel.Controls.Add(this.lblY);
            this.toolOptionsPanel.Controls.Add(this.lblX);
            this.toolOptionsPanel.Controls.Add(this.txtCoordY);
            this.toolOptionsPanel.Controls.Add(this.txtCoordX);
            this.toolOptionsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolOptionsPanel.Location = new System.Drawing.Point(0, 24);
            this.toolOptionsPanel.Name = "toolOptionsPanel";
            this.toolOptionsPanel.Size = new System.Drawing.Size(1832, 40);
            this.toolOptionsPanel.TabIndex = 1;
            // 
            // lblSaveCursor
            // 
            this.lblSaveCursor.AutoSize = true;
            this.lblSaveCursor.BackColor = System.Drawing.Color.Lime;
            this.lblSaveCursor.Location = new System.Drawing.Point(173, 11);
            this.lblSaveCursor.Name = "lblSaveCursor";
            this.lblSaveCursor.Size = new System.Drawing.Size(103, 13);
            this.lblSaveCursor.TabIndex = 4;
            this.lblSaveCursor.Text = "F1 Cursor Speichern";
            // 
            // lblY
            // 
            this.lblY.AutoSize = true;
            this.lblY.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblY.Location = new System.Drawing.Point(67, 11);
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(21, 16);
            this.lblY.TabIndex = 3;
            this.lblY.Text = "Y:";
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblX.Location = new System.Drawing.Point(5, 11);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(20, 16);
            this.lblX.TabIndex = 2;
            this.lblX.Text = "X:";
            // 
            // txtCoordY
            // 
            this.txtCoordY.Location = new System.Drawing.Point(103, 9);
            this.txtCoordY.Name = "txtCoordY";
            this.txtCoordY.Size = new System.Drawing.Size(29, 20);
            this.txtCoordY.TabIndex = 1;
            // 
            // txtCoordX
            // 
            this.txtCoordX.Location = new System.Drawing.Point(31, 10);
            this.txtCoordX.Name = "txtCoordX";
            this.txtCoordX.Size = new System.Drawing.Size(29, 20);
            this.txtCoordX.TabIndex = 0;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 1021);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1832, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(118, 17);
            this.toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tabHistory.Location = new System.Drawing.Point(4, 22);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistory.Size = new System.Drawing.Size(242, 1017);
            this.tabHistory.TabIndex = 1;
            this.tabHistory.Text = "History";
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage1.Controls.Add(this.panelLayerContainer);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(242, 1017);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Layers";
            // 
            // panelLayerContainer
            // 
            this.panelLayerContainer.AutoScroll = true;
            this.panelLayerContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelLayerContainer.Location = new System.Drawing.Point(2, 7);
            this.panelLayerContainer.Name = "panelLayerContainer";
            this.panelLayerContainer.Size = new System.Drawing.Size(230, 1000);
            this.panelLayerContainer.TabIndex = 0;
            // 
            // layerTabControl
            // 
            this.layerTabControl.Controls.Add(this.tabPage1);
            this.layerTabControl.Controls.Add(this.tabHistory);
            this.layerTabControl.Controls.Add(this.tabAdjustments);
            this.layerTabControl.Dock = System.Windows.Forms.DockStyle.Right;
            this.layerTabControl.Location = new System.Drawing.Point(1832, 0);
            this.layerTabControl.Name = "layerTabControl";
            this.layerTabControl.SelectedIndex = 0;
            this.layerTabControl.Size = new System.Drawing.Size(250, 1043);
            this.layerTabControl.TabIndex = 0;
            // 
            // tabAdjustments
            // 
            this.tabAdjustments.Location = new System.Drawing.Point(4, 22);
            this.tabAdjustments.Name = "tabAdjustments";
            this.tabAdjustments.Padding = new System.Windows.Forms.Padding(3);
            this.tabAdjustments.Size = new System.Drawing.Size(242, 1017);
            this.tabAdjustments.TabIndex = 2;
            this.tabAdjustments.Text = "Adjustments";
            this.tabAdjustments.UseVisualStyleBackColor = true;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControlMain.Location = new System.Drawing.Point(0, 64);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1832, 957);
            this.tabControlMain.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(2082, 1043);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolOptionsPanel);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.layerTabControl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Image Wiz";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolOptionsPanel.ResumeLayout(false);
            this.toolOptionsPanel.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.layerTabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newCtrlNToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem layerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem filterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem infoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveCtrlSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsCtrlAltSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveForWebCtrlAltWToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitCtrlF4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem undoCtrlZToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sTepForwardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stepBackwardCtrlAltZToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cutCtrlXToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyCtrlCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteCtrlVToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adjustmentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem brightnessContrastToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem levelsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem curvesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exposureToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imageSizeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imageRotationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem flipHorizontallyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem flipVerticallyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem layerToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem layerFromBackgroundToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem layerFromCopyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem layerFromCutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem arrangeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bringToFrontToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bringForwardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bringToBackToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bringBackwardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mergeDownToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mergeVisibleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem flattenImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showHideLayersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showHideToolboxToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem infoToolStripMenuItem1;
        private System.Windows.Forms.Panel toolOptionsPanel;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private TabPage tabHistory;
        private TabPage tabPage1;
        private TabControl layerTabControl;
        private TabPage tabAdjustments;
        private TabControl tabControlMain;
        
        private ToolStripMenuItem toolStripMenuSaveAll;
        private Panel panelLayerContainer;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private TextBox txtCoordY;
        private TextBox txtCoordX;
        private Label lblX;
        private Label lblY;
        private Label lblSaveCursor;
    }
}

