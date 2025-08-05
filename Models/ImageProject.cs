using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ImageWiz.Models
{
    public class ImageProject : IDisposable
    {
        public string ProjectName { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        private List<Layer> layers;
        private Bitmap cachedRender = null;
        private bool cacheValid = false;

        public void RemoveLayer(string name)
        {
            var layer = layers.FirstOrDefault(l => l.Name == name);
            if (layer != null)
            {
                layer.Dispose(); // Wichtig: Speicher freigeben
                layers.Remove(layer);
                InvalidateCache(); // Bild neu rendern
            }
        }

        public ImageProject(string name, int width, int height)
        {
            ProjectName = name;
            Width = width;
            Height = height;
            layers = new List<Layer>();
        }

        public void AddLayer(string name, Bitmap bmp)
        {
            if (!layers.Any(l => l.Name == name))
            {
                layers.Add(new Layer(name, bmp));
                InvalidateCache();
            }
        }

        public IEnumerable<string> GetLayerNames()
        {
            var names = layers.Select(l => l.Name).ToList();
            names.Reverse(); // oben zuerst
            return names;
        }

        public bool TryGetLayerBitmap(string name, out Bitmap bmp)
        {
            var layer = layers.FirstOrDefault(l => l.Name == name);
            bmp = layer?.Image;
            return bmp != null;
        }

        public void ToggleLayerVisibility(string name)
        {
            var layer = layers.FirstOrDefault(l => l.Name == name);
            if (layer != null)
            {
                layer.Visible = !layer.Visible;
                InvalidateCache();
            }
        }

        public Layer GetLayer(string name)
        {
            return layers.FirstOrDefault(l => l.Name == name);
        }

        public Bitmap Render()
        {
            if (cacheValid && cachedRender != null)
            {
                return new Bitmap(cachedRender); // Kopie returnen, um Cache zu schützen
            }

            Bitmap final = new Bitmap(Width, Height);
            using (Graphics g = Graphics.FromImage(final))
            {
                foreach (var layer in layers.Where(l => l.Visible))
                {
                    if (layer.Image != null)
                    {
                        ColorMatrix matrix = new ColorMatrix
                        {
                            Matrix33 = layer.Opacity / 255f // Alpha-Wert (0.0 – 1.0)
                        };

                        using (ImageAttributes attributes = new ImageAttributes())
                        {
                            attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                            Rectangle destRect = new Rectangle(0, 0, layer.Image.Width, layer.Image.Height);
                            g.DrawImage(
                                layer.Image,
                                destRect,
                                0, 0, layer.Image.Width, layer.Image.Height,
                                GraphicsUnit.Pixel,
                                attributes
                            );
                        }
                    }
                }

            }

            cachedRender?.Dispose();
            cachedRender = new Bitmap(final); // Cache setzen
            cacheValid = true;

            return final;
        }

        public void InvalidateCache()
        {
            cacheValid = false;
        }

        // Dispose aller Layers (für Cleanup bei Tab-Schließen)
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (var layer in layers)
                {
                    layer.Dispose();
                }
                layers.Clear();
                cachedRender?.Dispose();
                cachedRender = null;
                cacheValid = false;
            }
        }

        ~ImageProject()
        {
            Dispose(false);
        }
    }
}