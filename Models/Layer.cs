using System;
using System.Drawing;

namespace ImageWiz.Models
{
    public class Layer : IDisposable
    {
        public string Name { get; set; }
        public Bitmap Image { get; set; }
        public bool Visible { get; set; } = true;

        public int Opacity { get; set; } = 255;


        public Layer(string name, Bitmap bmp)
        {
            Name = name;
            Image = bmp;
            Visible = true;
        }

        // Dispose des Bitmaps
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Image?.Dispose();
                Image = null;
            }
        }

        ~Layer()
        {
            Dispose(false);
        }
    }
}