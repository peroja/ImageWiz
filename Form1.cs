//*****************************************************************************************************
//
//  Project: ImageWiz
//  Open Source under the MIT License
//
//  Copyright (c) 2025 Randy J. Tomlinson
//
//  Permission is hereby granted, free of charge, to any person obtaining a copy
//  of this software and associated documentation files (the "Software"), to deal
//  in the Software without restriction, including without limitation the rights
//  to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//  copies of the Software, and to permit persons to whom the Software is
//  furnished to do so, subject to the following conditions:
//
//  The above copyright notice and this permission notice shall be included in all
//  copies or substantial portions of the Software.
//
//  THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//  IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//  FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//  AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//  LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//  OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//  SOFTWARE.
//
//*****************************************************************************************************


using ImageWiz.Models;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using ImageWiz.Controls;
using System.Threading.Tasks;

namespace ImageWiz
{
    public partial class Form1 : Form
    {
        private frmToolBox toolboxForm;
        private ToolType currentTool;
        private bool isFrameless = false;
        private Point previousPoint = Point.Empty; // Für kontinuierliches Zeichnen (Pen-Tool)
        private int penSize = 5; // Initiale Pinselgröße
        private int brushIntensity = 100; // Initiale Intensität (Opacity in %)
        private int eraserSize = 5; // Initiale Radiergummi-Größe

        // Dynamische Controls für Pen
        private PictureBox pbBrushSizePreview; // Für Pen Size-Vorschau
        private TrackBar tbBrushsize;
        private PictureBox pbBrushIntensityPreview; // Für Pen Intensity-Vorschau
        private TrackBar tbBrushintensity;
        private Panel pnColor;

        // Dynamische Controls für Eraser
        private PictureBox pbEraserSizePreview; // Für Eraser Size-Vorschau
        private TrackBar tbEraserSize;
        private ContextMenuStrip layerContextMenu;
        private Panel selectedLayerPanel; // merken, welcher Layer geklickt wurde

        public Form1()
        {
            InitializeComponent();
            toolboxForm = new frmToolBox(this);
            toolboxForm.ToolSelected += ToolboxForm_ToolSelected;
            toolboxForm.Show();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            tabControlMain.DrawItem += tabControlMain_DrawItem; // Für Zeichnen des X
            tabControlMain.MouseDown += tabControlMain_MouseDown; // Für Click auf X
            tabControlMain.ItemSize = new Size(120, 20); // Feste Breite (120 Pixel), Höhe 20 – passe an
            tabControlMain.SizeMode = TabSizeMode.Normal; // Geändert zu Normal für bessere Skalierbarkeit
            newToolStripMenuItem.Click += NewLayer_Click;
            layerContextMenu = new ContextMenuStrip();
            layerContextMenu.Items.Add("Umbenennen", null, RenameLayer_Click);
            layerContextMenu.Items.Add("Löschen", null, DeleteLayer_Click);
            layerContextMenu.Items.Add("Transparenz...", null, SetLayerOpacity_Click);
           

        }

        private void SetLayerOpacity_Click(object sender, EventArgs e)
        {
            if (selectedLayerPanel == null) return;
            string layerName = selectedLayerPanel.Tag as string;

            if (tabControlMain.SelectedTab?.Tag is Tuple<ImageProject, string> tagTuple)
            {
                var project = tagTuple.Item1;
                var layer = project.GetLayer(layerName);

                if (layer != null)
                {
                    int currentPercent = (int)Math.Round(layer.Opacity / 2.55); // 0–100%

                    using (frmOpacity dlg = new frmOpacity(currentPercent))
                    {
                        if (dlg.ShowDialog() == DialogResult.OK)
                        {
                            int percent = dlg.SelectedOpacity;
                            int alpha = (int)(255 * (percent / 100.0));
                            layer.Opacity = alpha;
                            project.InvalidateCache();

                            PictureBox pb = GetPictureBoxFromActiveTab();
                            if (pb != null)
                            {
                                var oldImg = pb.Image;
                                pb.Image = project.Render();
                                oldImg?.Dispose();
                                pb.Invalidate();
                            }
                        }
                    }
                }
            }
        }



        private void NewLayer_Click(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab?.Tag is Tuple<ImageProject, string> tagTuple)
            {
                var project = tagTuple.Item1;

                Bitmap newLayer = new Bitmap(project.Width, project.Height);
                using (Graphics g = Graphics.FromImage(newLayer))
                {
                    g.Clear(Color.Transparent);
                }

                // Eindeutigen Layernamen erzeugen
                string baseName = "Layer";
                int index = 1;
                var existingNames = project.GetLayerNames().ToList();
                string newLayerName = $"{baseName} {index}";

                while (existingNames.Contains(newLayerName))
                {
                    index++;
                    newLayerName = $"{baseName} {index}";
                }

                project.AddLayer(newLayerName, newLayer);
                UpdateLayerList(project);

                PictureBox pb = GetPictureBoxFromActiveTab();
                if (pb != null)
                {
                    var oldImage = pb.Image;
                    pb.Image = project.Render();
                    oldImage?.Dispose();
                    pb.Size = pb.Image.Size;
                    pb.Invalidate();
                }
            }
        }




        public static int CheckerGrayValue => Properties.Settings.Default.CheckerGrayValue;
        public static int CheckerTileSize { get; set; } = 8; // Optional: Kachelgröße
        private ImageManager imgManager = new ImageManager();
        public Color GetToolboxBackgroundColor()
        {
            return toolboxForm?.BackgroundColor ?? Color.Black;
        }




        private void UpdateRulerCrosshair(Point mouseLocation, RulerControl topRuler, RulerControl leftRuler, Control relativeTo)
        {
            Point globalMouse = relativeTo.PointToScreen(mouseLocation);
            topRuler.MousePositionGlobal = topRuler.PointToClient(globalMouse);
            leftRuler.MousePositionGlobal = leftRuler.PointToClient(globalMouse);
            topRuler.Invalidate();
            leftRuler.Invalidate();
        }
        private void tabControlMain_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage tab = tabControlMain.TabPages[e.Index];
            Rectangle tabRect = tabControlMain.GetTabRect(e.Index);
            // Erhöhe den Platz für Text + X (optional: Setze Tab-Breite im Konstruktor: tabControlMain.ItemSize = new Size(100, 20);)
            Rectangle textRect = new Rectangle(tabRect.Left + 4, tabRect.Top + 4, tabRect.Width - 20, tabRect.Height - 8); // Text links, Platz für X rechts
            Rectangle closeRect = new Rectangle(tabRect.Right - 15, tabRect.Top + 4, 10, 10); // X ganz rechts
            // Zeichne den Tab-Text (links ausgerichtet)
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near })
            {
                e.Graphics.DrawString(tab.Text, Font, Brushes.Black, textRect, sf);
            }
            // Zeichne das X (rot, ändere zu Gray für dezenter)
            using (Pen pen = new Pen(Color.Red, 2))
            {
                e.Graphics.DrawLine(pen, closeRect.Left, closeRect.Top, closeRect.Right, closeRect.Bottom);
                e.Graphics.DrawLine(pen, closeRect.Right, closeRect.Top, closeRect.Left, closeRect.Bottom);
            }
        }
        private void tabControlMain_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < tabControlMain.TabCount; i++)
            {
                Rectangle tabRect = tabControlMain.GetTabRect(i);
                Rectangle closeRect = new Rectangle(tabRect.Right - 15, tabRect.Top + 4, 10, 10);
                if (closeRect.Contains(e.Location))
                {
                    var tab = tabControlMain.TabPages[i];
                    if (tab.Tag is Tuple<ImageProject, string> tagTuple && tagTuple.Item1 != null)
                    {
                        tagTuple.Item1.Dispose(); // Dispose Project nur wenn Tuple und Project vorhanden
                    }
                    tabControlMain.TabPages.RemoveAt(i); // Schließe den Tab
                    break;
                }
            }
        }
        private PictureBox GetPictureBoxFromActiveTab()
        {
            if (tabControlMain.SelectedTab?.Controls.Count > 0)
            {
                var container = tabControlMain.SelectedTab.Controls[0]; // Das Hauptpanel
                foreach (Control ctrl in container.Controls)
                {
                    if (ctrl is Panel imagePanel)
                    {
                        foreach (Control inner in imagePanel.Controls)
                        {
                            if (inner is PictureBox pb)
                                return pb;
                        }
                    }
                }
            }
            return null;
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                // Dein alter Code...
            }
            else if (e.Control && e.KeyCode == Keys.V)
            {
                if (Clipboard.ContainsImage())
                {
                    Image clipboardImage = Clipboard.GetImage();
                    if (tabControlMain.SelectedTab?.Tag is Tuple<ImageProject, string> tagTuple)
                    {
                        var project = tagTuple.Item1;
                        Bitmap bmp = new Bitmap(clipboardImage);
                        project.AddLayer("Layer 1", bmp);
                        // Neu rendern und anzeigen
                        PictureBox pb = GetPictureBoxFromActiveTab();
                        if (pb == null)
                        {
                            MessageBox.Show("Fehler beim Zugriff auf die Bildanzeige.");
                            return;
                        }
                        var oldImage = pb.Image;
                        pb.Image = project.Render();
                        oldImage?.Dispose(); // Dispose altes Image
                        pb.Size = pb.Image.Size;
                        Panel panel = pb.Parent as Panel;
                        pb.Location = new Point(
                            (panel.ClientSize.Width - pb.Width) / 2,
                            (panel.ClientSize.Height - pb.Height) / 2
                        );
                        panel.PerformLayout();
                        // 🔧 HIER EINSETZEN: Layer-Liste aktualisieren
                        UpdateLayerList(project); //<-- DAS MUSS REIN
                    }
                    else
                    {
                        // Fallback: Erstelle neues Projekt, wenn kein Tab aktiv
                        Bitmap bmp = new Bitmap(clipboardImage);
                        HandleNewImageCreated("Clipboard Paste", bmp);
                    }
                }
                else
                {
                    MessageBox.Show("Kein Bild in der Zwischenablage.", "Paste-Fehler");
                }
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F1)
            {
                SaveCursorPosition();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F2)
            {
                ReleaseCursorPosition();
                e.Handled = true;
            }
        }
        private void SaveCursorPosition()
        {
            var imagePanel = GetActiveImagePanel();
            if (imagePanel != null)
            {
                Point currentPos = imagePanel.PointToClient(Cursor.Position);
                Properties.Settings.Default.MemoryX = currentPos.X;
                Properties.Settings.Default.MemoryY = currentPos.Y;
                Properties.Settings.Default.Save();
                lblSaveCursor.BackColor = Color.Red;
                lblSaveCursor.Text = "F2 Cursor Release";
            }
        }

        private void ReleaseCursorPosition()
        {
            var imagePanel = GetActiveImagePanel();
            if (imagePanel != null)
            {
                int savedX = Properties.Settings.Default.MemoryX;
                int savedY = Properties.Settings.Default.MemoryY;
                if (savedX < 0 || savedY < 0 || savedX >= imagePanel.ClientSize.Width || savedY >= imagePanel.ClientSize.Height)
                {
                    MessageBox.Show("Ausserhalb des möglichen Bereiches");
                    return;
                }
                Cursor.Position = imagePanel.PointToScreen(new Point(savedX, savedY));
                lblSaveCursor.BackColor = Color.LightGreen;
                lblSaveCursor.Text = "F1 Cursor Speichern";
            }
        }

        private Panel GetActiveImagePanel()
        {
            if (tabControlMain.SelectedTab?.Controls.Count > 0)
            {
                var container = tabControlMain.SelectedTab.Controls[0] as Panel;
                if (container != null)
                {
                    return container.Controls.OfType<Panel>().FirstOrDefault(p => p.Dock == DockStyle.Fill && p.BackColor == Color.Transparent);
                }
            }
            return null;
        }

        private void showHideLayersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            layerTabControl.Visible = !layerTabControl.Visible; // Toggt das neue TabControl
        }
        private void ToggleWindowBorder()
        {
            isFrameless = !isFrameless;
            if (isFrameless)
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                toolboxForm.FormBorderStyle = FormBorderStyle.None;
                toolboxForm.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.WindowState = FormWindowState.Maximized;
                toolboxForm.FormBorderStyle = FormBorderStyle.SizableToolWindow;
                toolboxForm.WindowState = FormWindowState.Normal;
            }
        }
        private void ToolboxForm_ToolSelected(ToolType selectedTool)
        {
            currentTool = selectedTool;
            toolStripStatusLabel1.Text = $"Aktives Werkzeug: {selectedTool}";

            // Entferne immer alle Options vor dem Hinzufügen neuer
            RemoveAllToolOptions();

            if (currentTool == ToolType.Pen)
            {
                Cursor = Cursors.Cross; // Oder ein Pen-Cursor

                // Erstelle Controls für Pen, falls nicht vorhanden
                if (tbBrushsize == null)
                {
                    tbBrushsize = new TrackBar
                    {
                        Minimum = 1,
                        Maximum = 50,
                        Value = penSize,
                        Width = 100,
                        Height = 27
                    };
                    tbBrushsize.Scroll += TbBrushsize_Scroll;

                    tbBrushintensity = new TrackBar
                    {
                        Minimum = 0,
                        Maximum = 100,
                        Value = brushIntensity,
                        Width = 100,
                        Height = 27
                    };
                    tbBrushintensity.Scroll += TbBrushintensity_Scroll;

                    // Neu: PictureBox für Size-Vorschau (ersetzt lblBrushsize)
                    pbBrushSizePreview = new PictureBox
                    {
                        Size = new Size(50, 50), // Klein, aber sichtbar
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle // Optional: Rahmen
                    };
                    pbBrushSizePreview.Paint += PbBrushSizePreview_Paint; // Zeichne Kreis

                    // Neu: PictureBox für Intensity-Vorschau (ersetzt lblBrushintensity)
                    pbBrushIntensityPreview = new PictureBox
                    {
                        Size = new Size(50, 50),
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };
                    pbBrushIntensityPreview.Paint += PbBrushIntensityPreview_Paint; // Zeichne gefüllten Kreis

                    pnColor = new Panel
                    {
                        Size = new Size(30, 30),
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };
                    pnColor.Click += (s, e) =>
                    {
                        using (ColorDialog dlg = new ColorDialog())
                        {
                            dlg.Color = toolboxForm.ForegroundColor;
                            if (dlg.ShowDialog() == DialogResult.OK)
                            {
                                toolboxForm.ForegroundColor = dlg.Color;
                                pnColor.BackColor = dlg.Color;
                            }
                        }
                    };
                }

                // Füge Controls für Pen zum Panel hinzu und positioniere sie
                toolOptionsPanel.Controls.Add(pbBrushSizePreview);
                toolOptionsPanel.Controls.Add(tbBrushsize);
                toolOptionsPanel.Controls.Add(pbBrushIntensityPreview);
                toolOptionsPanel.Controls.Add(tbBrushintensity);
                toolOptionsPanel.Controls.Add(pnColor);

                // Positionierung: Starte ab X=300, Abstand 10px, vertikal zentriert (angepasst für 50px Höhe)
                int startX = 300;
                int yCenter = (toolOptionsPanel.Height - 50) / 2; // Für PictureBoxes (Höhe 50)

                pbBrushSizePreview.Location = new Point(startX, yCenter);
                tbBrushsize.Location = new Point(pbBrushSizePreview.Right + 10, yCenter + (50 - tbBrushsize.Height) / 2); // Vertikal anpassen

                pbBrushIntensityPreview.Location = new Point(tbBrushsize.Right + 10, yCenter);
                tbBrushintensity.Location = new Point(pbBrushIntensityPreview.Right + 10, yCenter + (50 - tbBrushintensity.Height) / 2);

                pnColor.Location = new Point(tbBrushintensity.Right + 10, yCenter + (50 - pnColor.Height) / 2);

                toolOptionsPanel.PerformLayout();

                // Initial zeichnen für Pen
                pbBrushSizePreview.Invalidate();
                pbBrushIntensityPreview.Invalidate();
            }
            else if (currentTool == ToolType.Eraser)
            {
                Cursor = Cursors.Cross; // Ähnlich wie Pen

                // Erstelle Controls für Eraser, falls nicht vorhanden
                if (tbEraserSize == null)
                {
                    tbEraserSize = new TrackBar
                    {
                        Minimum = 1,
                        Maximum = 50,
                        Value = eraserSize,
                        Width = 100,
                        Height = 27
                    };
                    tbEraserSize.Scroll += TbEraserSize_Scroll;

                    // PictureBox für Eraser Size-Vorschau
                    pbEraserSizePreview = new PictureBox
                    {
                        Size = new Size(50, 50),
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle // Optional: Rahmen
                    };
                    pbEraserSizePreview.Paint += PbEraserSizePreview_Paint; // Zeichne Kreis
                }

                // Füge Controls für Eraser zum Panel hinzu und positioniere sie
                toolOptionsPanel.Controls.Add(pbEraserSizePreview);
                toolOptionsPanel.Controls.Add(tbEraserSize);

                // Positionierung: Starte ab X=300, Abstand 10px, vertikal zentriert
                int startX = 300;
                int yCenter = (toolOptionsPanel.Height - 50) / 2;

                pbEraserSizePreview.Location = new Point(startX, yCenter);
                tbEraserSize.Location = new Point(pbEraserSizePreview.Right + 10, yCenter + (50 - tbEraserSize.Height) / 2);

                toolOptionsPanel.PerformLayout();

                // Initial zeichnen für Eraser
                pbEraserSizePreview.Invalidate();
            }
        }
        private void RemoveAllToolOptions()
        {
            RemovePenOptions();
            RemoveEraserOptions();
        }
        private void TbBrushsize_Scroll(object sender, EventArgs e)
        {
            penSize = tbBrushsize.Value;
            if (pbBrushSizePreview != null) pbBrushSizePreview.Invalidate(); // Neuzeichnen
        }

        private void TbBrushintensity_Scroll(object sender, EventArgs e)
        {
            brushIntensity = tbBrushintensity.Value;
            if (pbBrushIntensityPreview != null) pbBrushIntensityPreview.Invalidate(); // Neuzeichnen
        }

        private void PbBrushSizePreview_Paint(object sender, PaintEventArgs e)
        {
            // Zeichne Outline-Kreis für Size (wie Photoshop: Nur Rand, skalierbar)
            using (Pen outlinePen = new Pen(Color.Black, 2f)) // Dicker Rand für Sichtbarkeit
            {
                int diameter = penSize; // Direkt Value als Durchmesser
                int x = (pbBrushSizePreview.Width - diameter) / 2;
                int y = (pbBrushSizePreview.Height - diameter) / 2;
                e.Graphics.DrawEllipse(outlinePen, x, y, diameter, diameter);
            }
        }

        private void PbBrushIntensityPreview_Paint(object sender, PaintEventArgs e)
        {
            // Zeichne gefüllten Kreis für Intensity (Opacity anwenden, wie Härte in Photoshop)
            int diameter = 40; // Feste Größe für Vorschau
            int alpha = (brushIntensity * 255) / 100; // Intensity als Alpha
            using (Brush fillBrush = new SolidBrush(Color.FromArgb(alpha, Color.Black)))
            {
                int x = (pbBrushIntensityPreview.Width - diameter) / 2;
                int y = (pbBrushIntensityPreview.Height - diameter) / 2;
                e.Graphics.FillEllipse(fillBrush, x, y, diameter, diameter);
            }
        }

        private void RemovePenOptions()
        {
            if (tbBrushsize == null) return;

            toolOptionsPanel.Controls.Remove(pbBrushSizePreview);
            toolOptionsPanel.Controls.Remove(tbBrushsize);
            toolOptionsPanel.Controls.Remove(pbBrushIntensityPreview);
            toolOptionsPanel.Controls.Remove(tbBrushintensity);
            toolOptionsPanel.Controls.Remove(pnColor);

            // Events freigeben
            if (tbBrushsize != null) tbBrushsize.Scroll -= TbBrushsize_Scroll;
            if (tbBrushintensity != null) tbBrushintensity.Scroll -= TbBrushintensity_Scroll;
            if (pbBrushSizePreview != null) pbBrushSizePreview.Paint -= PbBrushSizePreview_Paint;
            if (pbBrushIntensityPreview != null) pbBrushIntensityPreview.Paint -= PbBrushIntensityPreview_Paint;

            pbBrushSizePreview = null;
            pbBrushIntensityPreview = null;
            tbBrushsize = null;
            tbBrushintensity = null;
            pnColor = null;

            toolOptionsPanel.PerformLayout();
        }

        private void TbEraserSize_Scroll(object sender, EventArgs e)
        {
            eraserSize = tbEraserSize.Value;
            if (pbEraserSizePreview != null) pbEraserSizePreview.Invalidate(); // Neuzeichnen
        }

        private void PbEraserSizePreview_Paint(object sender, PaintEventArgs e)
        {
            // Zeichne Outline-Kreis für Eraser Size (ähnlich wie Pen)
            using (Pen outlinePen = new Pen(Color.Black, 2f))
            {
                int diameter = eraserSize;
                int x = (pbEraserSizePreview.Width - diameter) / 2;
                int y = (pbEraserSizePreview.Height - diameter) / 2;
                e.Graphics.DrawEllipse(outlinePen, x, y, diameter, diameter);
            }
        }

        private void RemoveEraserOptions()
        {
            if (tbEraserSize == null) return;

            toolOptionsPanel.Controls.Remove(pbEraserSizePreview);
            toolOptionsPanel.Controls.Remove(tbEraserSize);

            // Events freigeben
            if (tbEraserSize != null) tbEraserSize.Scroll -= TbEraserSize_Scroll;
            if (pbEraserSizePreview != null) pbEraserSizePreview.Paint -= PbEraserSizePreview_Paint;

            pbEraserSizePreview = null;
            tbEraserSize = null;

            toolOptionsPanel.PerformLayout();
        }

        private void showHideToolboxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (toolboxForm.Visible)
                toolboxForm.Hide();
            else
            {
                toolboxForm.Show();
                toolboxForm.BringToFront();
            }
        }
        private void HandleNewProjectCreated(ImageProject project, string backgroundOption)
        {
            string unit = Properties.Settings.Default.RulerUnit;
            // Hintergrund basierend auf übergebener Option erstellen
            Bitmap backgroundBmp = new Bitmap(project.Width, project.Height);
            using (Graphics g = Graphics.FromImage(backgroundBmp))
            {
                if (backgroundOption == "White")
                    g.Clear(Color.White);
                else if (backgroundOption == "Black")
                    g.Clear(Color.Black);
                else if (backgroundOption == "Transparent")
                {
                    // Checkerboard für Transparenz
                    Bitmap checkerboard = GenerateCheckerboard(project.Width, project.Height, CheckerTileSize);
                    g.DrawImage(checkerboard, 0, 0);
                    checkerboard.Dispose();
                }
                else if (backgroundOption == "Toolbox Background")
                    g.Clear(GetToolboxBackgroundColor());
            }
            project.AddLayer("Hintergrund", backgroundBmp);

            // Tab & Projekt
            TabPage newTab = new TabPage(project.ProjectName);
            // Panels
            Panel panelContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gray,
                AutoScroll = true
            };
            var topRuler = new RulerControl
            {
                Orientation = RulerOrientation.Horizontal,
                Dock = DockStyle.Top,
                Height = 25,
                UnitSystem = unit
            };
            var leftRuler = new RulerControl
            {
                Orientation = RulerOrientation.Vertical,
                Dock = DockStyle.Left,
                Width = 25,
                UnitSystem = unit
            };
            PictureBox pb = new PictureBox
            {
                Image = project.Render(),
                SizeMode = PictureBoxSizeMode.Normal,
                Size = new Size(project.Width, project.Height)
            };
            Panel imagePanel = new Panel
            {
                AutoScroll = false,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill
            };
            pb.Location = new Point(
                (imagePanel.ClientSize.Width - pb.Width) / 2,
                (imagePanel.ClientSize.Height - pb.Height) / 2
            );
            imagePanel.Controls.Add(pb);
            imagePanel.Resize += (s, e) =>
            {
                pb.Location = new Point(
                    (imagePanel.ClientSize.Width - pb.Width) / 2,
                    (imagePanel.ClientSize.Height - pb.Height) / 2
                );
            };
            imagePanel.MouseMove += (s, e) =>
            {
                UpdateRulerCrosshair(e.Location, topRuler, leftRuler, imagePanel);
                txtCoordX.Text = $"X: {e.X}";
                txtCoordY.Text = $"Y: {e.Y}";
            };
            pb.MouseMove += (s, e) =>
            {
                UpdateRulerCrosshair(e.Location, topRuler, leftRuler, pb);
                Point posInPanel = imagePanel.PointToClient(pb.PointToScreen(e.Location));
                txtCoordX.Text = $"X: {posInPanel.X}";
                txtCoordY.Text = $"Y: {posInPanel.Y}";
            };
            // Mouse-Events für Tools (z.B. Pen)
            pb.MouseDown += Pb_MouseDown;
            pb.MouseMove += Pb_MouseMove;
            pb.MouseUp += Pb_MouseUp;
            panelContainer.Controls.Add(imagePanel);
            panelContainer.Controls.Add(topRuler);
            panelContainer.Controls.Add(leftRuler);
            newTab.Controls.Add(panelContainer);
            newTab.Tag = new Tuple<ImageProject, string>(project, null);
            tabControlMain.TabPages.Add(newTab);
            tabControlMain.SelectedTab = newTab;
            UpdateLayerList(project);
        }
        private void exitCtrlF4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }
        private void newCtrlNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (frmNew frmNew = new frmNew())
            {
                frmNew.StartPosition = FormStartPosition.CenterParent;
                frmNew.OnNewProjectCreated += HandleNewProjectCreated;
                frmNew.ShowDialog(this); // NICHT erneut registrieren!
            }
        }
        // Neue Methode in Form1.cs hinzufügen
        private void HandleNewImageCreated(string name, Bitmap bmp)
        {
            string unit = Properties.Settings.Default.RulerUnit;
            TabPage newTab = new TabPage(name ?? "Unbenannt");
            Panel panelContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gray,
                AutoScroll = true
            };
            RulerControl topRuler = new RulerControl
            {
                Orientation = RulerOrientation.Horizontal,
                Height = 25,
                Dock = DockStyle.Top,
                UnitSystem = unit
            };
            RulerControl leftRuler = new RulerControl
            {
                Orientation = RulerOrientation.Vertical,
                Width = 25,
                Dock = DockStyle.Left,
                UnitSystem = unit
            };
            PictureBox pb = new PictureBox
            {
                Image = bmp,
                SizeMode = PictureBoxSizeMode.Normal,
                Size = new Size(bmp.Width, bmp.Height)
            };
            Panel imagePanel = new Panel
            {
                AutoScroll = false,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill
            };
            pb.Location = new Point(
                (imagePanel.ClientSize.Width - pb.Width) / 2,
                (imagePanel.ClientSize.Height - pb.Height) / 2
            );
            imagePanel.Controls.Add(pb);
            imagePanel.Resize += (s, e) =>
            {
                pb.Location = new Point(
                    (imagePanel.ClientSize.Width - pb.Width) / 2,
                    (imagePanel.ClientSize.Height - pb.Height) / 2
                );
            };
            imagePanel.MouseMove += (s, e) =>
            {
                UpdateRulerCrosshair(e.Location, topRuler, leftRuler, imagePanel);
                txtCoordX.Text = $"X: {e.X}";
                txtCoordY.Text = $"Y: {e.Y}";
            };
            pb.MouseMove += (s, e) =>
            {
                UpdateRulerCrosshair(e.Location, topRuler, leftRuler, pb);
                Point posInPanel = imagePanel.PointToClient(pb.PointToScreen(e.Location));
                txtCoordX.Text = $"X: {posInPanel.X}";
                txtCoordY.Text = $"Y: {posInPanel.Y}";
            };
            panelContainer.Controls.Add(imagePanel);
            panelContainer.Controls.Add(topRuler);
            panelContainer.Controls.Add(leftRuler);
            newTab.Controls.Add(panelContainer);
            tabControlMain.TabPages.Add(newTab);
            tabControlMain.SelectedTab = newTab;
            panelContainer.PerformLayout();
        }
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "Bilddateien (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Alle Dateien (*.*)|*.*";
                openDialog.Title = "Bild öffnen";
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openDialog.FileName;
                    string fileName = System.IO.Path.GetFileNameWithoutExtension(filePath); // Name ohne Extension für Tab
                    try
                    {
                        // Lese Dimensionen ohne volles Laden
                        using (Image tempImg = Image.FromFile(filePath))
                        {
                            int width = tempImg.Width;
                            int height = tempImg.Height;
                            // Erstelle Project
                            ImageProject project = new ImageProject(fileName, width, height);
                            // Erstelle Background basierend auf Settings
                            Bitmap backgroundBmp = new Bitmap(width, height);
                            string backgroundOption = Properties.Settings.Default.DefaultBGContent ?? "White";
                            using (Graphics g = Graphics.FromImage(backgroundBmp))
                            {
                                if (backgroundOption == "White")
                                    g.Clear(Color.White);
                                else if (backgroundOption == "Black")
                                    g.Clear(Color.Black);
                                else if (backgroundOption == "Transparent")
                                {
                                    Bitmap tile = new Bitmap(8, 8);
                                    using (Graphics gTile = Graphics.FromImage(tile))
                                    {
                                        gTile.FillRectangle(Brushes.LightGray, 0, 0, 4, 4);
                                        gTile.FillRectangle(Brushes.White, 4, 0, 4, 4);
                                        gTile.FillRectangle(Brushes.White, 0, 4, 4, 4);
                                        gTile.FillRectangle(Brushes.LightGray, 4, 4, 4, 4);
                                    }
                                    using (TextureBrush brush = new TextureBrush(tile))
                                    {
                                        g.FillRectangle(brush, 0, 0, width, height);
                                    }
                                    tile.Dispose();
                                }
                                else if (backgroundOption == "Toolbox Background")
                                    g.Clear(GetToolboxBackgroundColor());
                            }
                            project.AddLayer("Hintergrund", backgroundBmp);
                            // Entfernt: Task.Delay(100).Wait(); – Unnötig und blockierend
                            // Add Bild als Layer 1
                            using (Bitmap tempBmp = new Bitmap(filePath))
                            {
                                Bitmap layerBmp = new Bitmap(tempBmp);
                                project.AddLayer("Layer 1", layerBmp);
                            }
                            // Erstelle Tab mit gerendertem Project
                            CreateImageTab(fileName, project.Render());
                            // Update Layers und Ruler
                            UpdateLayerList(project);
                            if (tabControlMain.SelectedTab != null)
                            {
                                tabControlMain.SelectedTab.Tag = new Tuple<ImageProject, string>(project, filePath); // Speichere Pfad nur wenn SelectedTab existiert
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Öffnen der Datei: " + ex.Message, "Open-Fehler");
                    }
                }
            }
        }
        private void CreateImageTab(string tabName, Bitmap renderedImg)
        {
            string unit = Properties.Settings.Default.RulerUnit;
            TabPage newTab = new TabPage(tabName ?? "Unbenannt");
            Panel panelContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gray,
                AutoScroll = true
            };
            RulerControl topRuler = new RulerControl
            {
                Orientation = RulerOrientation.Horizontal,
                Height = 25,
                Dock = DockStyle.Top,
                UnitSystem = unit
            };
            RulerControl leftRuler = new RulerControl
            {
                Orientation = RulerOrientation.Vertical,
                Width = 25,
                Dock = DockStyle.Left,
                UnitSystem = unit
            };
            PictureBox pb = new PictureBox
            {
                Image = renderedImg,
                SizeMode = PictureBoxSizeMode.Normal,
                Size = new Size(renderedImg.Width, renderedImg.Height)
            };
            Panel imagePanel = new Panel
            {
                AutoScroll = false,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill
            };
            pb.Location = new Point(
                (imagePanel.ClientSize.Width - pb.Width) / 2,
                (imagePanel.ClientSize.Height - pb.Height) / 2
            );
            imagePanel.Controls.Add(pb);
            imagePanel.Resize += (s, e) =>
            {
                pb.Location = new Point(
                    (imagePanel.ClientSize.Width - pb.Width) / 2,
                    (imagePanel.ClientSize.Height - pb.Height) / 2
                );
            };
            imagePanel.MouseMove += (s, e) =>
            {
                Point globalMouse = imagePanel.PointToScreen(e.Location);
                topRuler.MousePositionGlobal = topRuler.PointToClient(globalMouse);
                leftRuler.MousePositionGlobal = leftRuler.PointToClient(globalMouse);
                topRuler.Invalidate();
                leftRuler.Invalidate();
            };
            panelContainer.Controls.Add(imagePanel);
            panelContainer.Controls.Add(topRuler);
            panelContainer.Controls.Add(leftRuler);
            newTab.Controls.Add(panelContainer);
            tabControlMain.TabPages.Add(newTab);
            tabControlMain.SelectedTab = newTab;
            panelContainer.PerformLayout();
        }
        private void saveCtrlSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == null)
            {
                MessageBox.Show("Kein Bild geöffnet.", "Save-Fehler");
                return;
            }
            TabPage activeTab = tabControlMain.SelectedTab;
            PictureBox pb = activeTab?.Controls.OfType<Panel>().FirstOrDefault()?
                .Controls.OfType<Panel>().FirstOrDefault()?
                .Controls.OfType<PictureBox>().FirstOrDefault();
            if (pb == null)
            {
                MessageBox.Show("Fehler: Bildanzeige nicht gefunden.", "Speicher-Fehler");
                return;
            }
            Bitmap bmp = pb.Image as Bitmap;
            string path = null;
            if (activeTab.Tag is Tuple<ImageProject, string> tagTuple)
            {
                path = tagTuple.Item2;
            }
            if (string.IsNullOrEmpty(path))
            {
                // Neues Bild: Direkt SaveDialog öffnen
                SaveWithDialog(activeTab, bmp);
            }
            else
            {
                try
                {
                    if (System.IO.File.Exists(path))
                    {
                        DialogResult result = MessageBox.Show("Bild existiert bereits! Überschreiben?", "Überschreiben?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            // Überschreiben
                            SaveImageToPath(bmp, path);
                            MessageBox.Show("Bild gespeichert.");
                        }
                        else
                        {
                            // Nein: SaveDialog öffnen
                            SaveWithDialog(activeTab, bmp);
                        }
                    }
                    else
                    {
                        // Pfad existiert nicht mehr: Speichere normal und zeige Message
                        SaveImageToPath(bmp, path);
                        MessageBox.Show("Bild gespeichert.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fehler beim Speichern: " + ex.Message, "Save-Fehler");
                }
            }
        }
        // Neue Hilfs-Methode: SaveDialog öffnen und speichern
        private void SaveWithDialog(TabPage tab, Bitmap bmp)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG (*.png)|*.png|BMP (*.bmp)|*.bmp";
                saveDialog.Title = "Bild speichern";
                saveDialog.DefaultExt = "jpg"; // Standard: JPG
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string newPath = saveDialog.FileName;
                    SaveImageToPath(bmp, newPath);
                    if (tab.Tag is Tuple<ImageProject, string> tagTuple)
                    {
                        tab.Tag = new Tuple<ImageProject, string>(tagTuple.Item1, newPath);
                    }
                    tab.Text = System.IO.Path.GetFileNameWithoutExtension(newPath); // Aktualisiere Tab-Name
                    MessageBox.Show("Bild gespeichert.");
                }
            }
        }
        // Neue Hilfs-Methode: Bild speichern (mit Format aus Extension)
        private void SaveImageToPath(Bitmap bmp, string path)
        {
            try
            {
                string extension = System.IO.Path.GetExtension(path).ToLower();
                ImageFormat format;
                switch (extension)
                {
                    case ".jpg":
                    case ".jpeg":
                        format = ImageFormat.Jpeg;
                        break;
                    case ".png":
                        format = ImageFormat.Png;
                        break;
                    case ".bmp":
                        format = ImageFormat.Bmp;
                        break;
                    default:
                        MessageBox.Show("Unbekanntes Format – Kann nicht speichern.");
                        return;
                }
                using (Bitmap saveBmp = (Bitmap)bmp.Clone()) // Clone für Save, um Lock zu vermeiden
                {
                    saveBmp.Save(path, format);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Speichern: " + ex.Message);
            }
        }
        private void toolStripMenuSaveAll_Click(object sender, EventArgs e)
        {
            if (tabControlMain.TabCount == 0)
            {
                MessageBox.Show("Keine Bilder geöffnet.", "Save All-Fehler");
                return;
            }
            var tabs = tabControlMain.TabPages.Cast<TabPage>().ToArray(); // Kopie der Tabs erstellen
            foreach (TabPage tab in tabs)
            {
                PictureBox pb = tab?.Controls.OfType<Panel>().FirstOrDefault()?
                    .Controls.OfType<Panel>().FirstOrDefault()?
                    .Controls.OfType<PictureBox>().FirstOrDefault();
                if (pb == null)
                {
                    MessageBox.Show("Fehler: Bildanzeige nicht gefunden.", "Speicher-Fehler");
                    continue;
                }
                Bitmap bmp = pb.Image as Bitmap;
                string path = null;
                if (tab.Tag is Tuple<ImageProject, string> tagTuple)
                {
                    path = tagTuple.Item2;
                }
                if (string.IsNullOrEmpty(path))
                {
                    // Neues Bild: SaveDialog für dieses Tab öffnen
                    SaveWithDialog(tab, bmp);
                }
                else
                {
                    try
                    {
                        if (System.IO.File.Exists(path))
                        {
                            DialogResult result = MessageBox.Show($"Bild '{tab.Text}' existiert bereits! Überschreiben?", "Überschreiben?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (result == DialogResult.Yes)
                            {
                                // Überschreiben
                                SaveImageToPath(bmp, path);
                                MessageBox.Show($"Bild '{tab.Text}' gespeichert.");
                            }
                            else
                            {
                                // Nein: SaveDialog für dieses Tab öffnen
                                SaveWithDialog(tab, bmp);
                            }
                        }
                        else
                        {
                            // Pfad existiert nicht mehr: Speichere normal und zeige Message
                            SaveImageToPath(bmp, path);
                            MessageBox.Show($"Bild '{tab.Text}' gespeichert.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Speichern: " + ex.Message, "Save-Fehler");
                    }
                }
            }
            // Optional: Abschließende Message für alle
            MessageBox.Show("Alle Bilder gespeichert.");
        }
        private void saveAsCtrlAltSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == null)
            {
                MessageBox.Show("Kein Bild geöffnet.", "Save As-Fehler");
                return;
            }
            TabPage activeTab = tabControlMain.SelectedTab;
            PictureBox pb = activeTab?.Controls.OfType<Panel>().FirstOrDefault()?
                .Controls.OfType<Panel>().FirstOrDefault()?
                .Controls.OfType<PictureBox>().FirstOrDefault();
            if (pb == null)
            {
                MessageBox.Show("Fehler: Bildanzeige nicht gefunden.", "Speicher-Fehler");
                return;
            }
            Bitmap bmp = pb.Image as Bitmap;
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG (*.png)|*.png|BMP (*.bmp)|*.bmp";
                saveDialog.Title = "Bild speichern als";
                saveDialog.DefaultExt = "jpg";
                saveDialog.FileName = activeTab.Text; // Vorschlag mit aktuellem Tab-Namen
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string newPath = saveDialog.FileName;
                    SaveImageToPath(bmp, newPath);
                    if (activeTab.Tag is Tuple<ImageProject, string> tagTuple)
                    {
                        activeTab.Tag = new Tuple<ImageProject, string>(tagTuple.Item1, newPath);
                    }
                    activeTab.Text = System.IO.Path.GetFileNameWithoutExtension(newPath); // Aktualisiere Tab-Name
                    MessageBox.Show("Bild gespeichert.");
                }
            }
        }
        private void UpdateLayerList(ImageProject project)
        {
            foreach (Control ctrl in panelLayerContainer.Controls)
            {
                if (ctrl is Panel layerPanel)
                {
                    foreach (Control inner in layerPanel.Controls)
                    {
                        if (inner is PictureBox preview && preview.Image != null)
                        {
                            preview.Image.Dispose(); // Dispose alte Previews vor Clear
                            preview.Image = null;
                        }
                    }
                }
            }
            panelLayerContainer.Controls.Clear(); // Alte Layer-Previews entfernen
            int yOffset = 0;
            int panelWidth = panelLayerContainer.ClientSize.Width;
            foreach (var layerName in project.GetLayerNames())
            {
                Panel layerPanel = new Panel
                {
                    Size = new Size(panelWidth - 2, 70),
                    Location = new Point(0, yOffset),
                    BackColor = Color.LightGray,
                    BorderStyle = BorderStyle.FixedSingle
                };

                layerPanel.ContextMenuStrip = layerContextMenu;
                layerPanel.Tag = layerName; // damit wir wissen, zu welchem Layer das gehört
                layerPanel.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Right)
                        selectedLayerPanel = (Panel)s;
                };

                // Auge
                PictureBox eyeIcon = new PictureBox
                {
                    Size = new Size(30, 24),
                    Location = new Point(5, 5),
                    Image = Properties.Resources.eye_open,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Cursor = Cursors.Hand,
                    Tag = layerName
                };
                eyeIcon.Click += (s, e) =>
                {
                    string lname = eyeIcon.Tag as string;
                    project.ToggleLayerVisibility(lname);
                    var layer = project.GetLayer(lname);
                    eyeIcon.Image = layer.Visible ? Properties.Resources.eye_open : Properties.Resources.eye_closed;
                    // Sicheres Finden der PictureBox
                    var selectedTab = tabControlMain.SelectedTab;
                    PictureBox pb = selectedTab?.Controls
                        .OfType<Panel>().FirstOrDefault()?
                        .Controls.OfType<Panel>().FirstOrDefault()?
                        .Controls.OfType<PictureBox>().FirstOrDefault();
                    if (pb != null)
                    {
                        var oldImage = pb.Image;
                        pb.Image = project.Render();
                        oldImage?.Dispose(); // Dispose altes Image
                        pb.Size = pb.Image.Size;
                    }
                };
                // Vorschau
                PictureBox preview = new PictureBox
                {
                    Size = new Size(60, 60),
                    Location = new Point(45, 5),
                    BorderStyle = BorderStyle.FixedSingle,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.White
                };
                if (project.TryGetLayerBitmap(layerName, out Bitmap bmp))
                {
                    using (Bitmap previewBmp = new Bitmap(bmp, preview.Size)) // Using für Dispose
                    {
                        preview.Image = new Bitmap(previewBmp); // Kopie für Assignment
                    }
                }
                // Name
                Label lbl = new Label
                {
                    AutoSize = false,
                    Size = new Size(panelWidth - 120, 24),
                    Location = new Point(115, 22),
                    Font = new Font("Segoe UI", 9, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = layerName.Length > 14 ? layerName.Substring(0, 14) + "..." : layerName
                };
                layerPanel.Controls.Add(eyeIcon);
                layerPanel.Controls.Add(preview);
                layerPanel.Controls.Add(lbl);
                panelLayerContainer.Controls.Add(layerPanel);
                yOffset += layerPanel.Height + 4;
            }
        }


        private void RenameLayer_Click(object sender, EventArgs e)
        {
            if (selectedLayerPanel == null) return;

            string oldName = selectedLayerPanel.Tag as string;
            string input = Microsoft.VisualBasic.Interaction.InputBox("Neuer Name für den Layer:", "Umbenennen", oldName);
            if (string.IsNullOrWhiteSpace(input) || input == oldName) return;

            if (tabControlMain.SelectedTab?.Tag is Tuple<ImageProject, string> tagTuple)
            {
                var project = tagTuple.Item1;
                var layer = project.GetLayer(oldName);
                if (layer != null)
                {
                    layer.Name = input;
                    UpdateLayerList(project);
                }
            }
        }

        private void DeleteLayer_Click(object sender, EventArgs e)
        {
            if (selectedLayerPanel == null) return;
            string name = selectedLayerPanel.Tag as string;

            if (MessageBox.Show($"Layer „{name}“ wirklich löschen?", "Löschen", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (tabControlMain.SelectedTab?.Tag is Tuple<ImageProject, string> tagTuple)
                {
                    var project = tagTuple.Item1;
                    var layer = project.GetLayer(name);
                    if (layer != null)
                    {
                        project.RemoveLayer(name); // musst du evtl. implementieren
                        UpdateLayerList(project);
                        PictureBox pb = GetPictureBoxFromActiveTab();
                        if (pb != null)
                        {
                            var oldImg = pb.Image;
                            pb.Image = project.Render();
                            oldImg?.Dispose();
                        }
                    }
                }
            }
        }



        private void saveForWebCtrlAltWToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == null)
            {
                MessageBox.Show("Kein Bild geöffnet.", "Save for Web-Fehler");
                return;
            }
            PictureBox pb = tabControlMain.SelectedTab?.Controls.OfType<Panel>().FirstOrDefault()?
                .Controls.OfType<Panel>().FirstOrDefault()?
                .Controls.OfType<PictureBox>().FirstOrDefault();
            if (pb == null)
            {
                MessageBox.Show("Fehler: Bildanzeige nicht gefunden.", "Speicher-Fehler");
                return;
            }
            Bitmap bmp = (Bitmap)pb.Image;
            string tabName = tabControlMain.SelectedTab.Text ?? "Unbenannt";
            frmSaveForWeb frm = new frmSaveForWeb(bmp, tabName);
            frm.ShowDialog();
        }
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSettings frm2 = new frmSettings();
            frm2.Show();
        }
        public static Bitmap GenerateCheckerboard(int width, int height, int tileSize)
        {
            int gray = Math.Max(0, Math.Min(CheckerGrayValue, 255)); // Clamp um ungültige Werte zu vermeiden
            Color c1 = Color.FromArgb(gray, gray, gray);
            Color c2 = Color.FromArgb(gray / 2, gray / 2, gray / 2);
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                for (int y = 0; y < height; y += tileSize)
                {
                    for (int x = 0; x < width; x += tileSize)
                    {
                        bool dark = ((x / tileSize) + (y / tileSize)) % 2 == 0;
                        using (Brush b = new SolidBrush(dark ? c2 : c1))
                        {
                            g.FillRectangle(b, x, y, tileSize, tileSize);
                        }
                    }
                }
            }
            return bmp;
        }
        private void Pb_MouseDown(object sender, MouseEventArgs e)
        {
            if ((currentTool != ToolType.Pen && currentTool != ToolType.Eraser) || e.Button != MouseButtons.Left) return;
            if (tabControlMain.SelectedTab?.Tag is Tuple<ImageProject, string> tagTuple && tagTuple.Item1 != null)
            {
                var project = tagTuple.Item1;
                // Hole obersten Layer oder erstelle neuen
                string activeLayerName = project.GetLayerNames().FirstOrDefault() ?? "Drawing Layer";
                if (!project.TryGetLayerBitmap(activeLayerName, out Bitmap layerBmp))
                {
                    // Neuen Layer, falls keiner da
                    Bitmap newLayerBmp = new Bitmap(project.Width, project.Height);
                    using (Graphics g = Graphics.FromImage(newLayerBmp)) g.Clear(Color.Transparent);
                    project.AddLayer(activeLayerName, newLayerBmp);
                    UpdateLayerList(project); // Refresh UI
                }
                previousPoint = e.Location;
            }
        }
        private void Pb_MouseMove(object sender, MouseEventArgs e)
        {
            if ((currentTool != ToolType.Pen && currentTool != ToolType.Eraser) || e.Button != MouseButtons.Left || previousPoint.IsEmpty) return;
            if (tabControlMain.SelectedTab?.Tag is Tuple<ImageProject, string> tagTuple && tagTuple.Item1 != null)
            {
                var project = tagTuple.Item1;
                string activeLayerName = project.GetLayerNames().FirstOrDefault();
                if (project.TryGetLayerBitmap(activeLayerName, out Bitmap layerBmp))
                {
                    using (Graphics g = Graphics.FromImage(layerBmp))
                    {
                        if (currentTool == ToolType.Pen)
                        {
                            Color baseColor = toolboxForm.ForegroundColor;
                            int alpha = (brushIntensity * 255) / 100; // Intensity als Opacity
                            Color penColor = Color.FromArgb(alpha, baseColor.R, baseColor.G, baseColor.B);

                            using (Pen pen = new Pen(penColor, penSize))
                            {
                                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                                g.DrawLine(pen, previousPoint, e.Location);
                            }
                        }
                        else if (currentTool == ToolType.Eraser)
                        {
                            // Für Eraser: Transparent zeichnen, um zu löschen
                            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy; // Ermöglicht echte Transparenz
                            using (Pen pen = new Pen(Color.Transparent, eraserSize))
                            {
                                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                                g.DrawLine(pen, previousPoint, e.Location);
                            }
                        }
                    }
                    project.InvalidateCache();
                    PictureBox pb = sender as PictureBox;
                    var oldImage = pb.Image;
                    pb.Image = project.Render();
                    oldImage?.Dispose();
                    pb.Invalidate();
                }
                previousPoint = e.Location;
            }
        }
        private void Pb_MouseUp(object sender, MouseEventArgs e)
        {
            if (currentTool == ToolType.Pen || currentTool == ToolType.Eraser)
            {
                previousPoint = Point.Empty; // Reset
            }
        }

        private void btnS1_Click(object sender, EventArgs e)
        {

        }

        private void btnM1_Click(object sender, EventArgs e)
        {

        }
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
    }
}