using System.Drawing;
using System.Windows.Forms;

namespace ImageWiz
{
    public class ImageManager
    {
        public Bitmap CurrentImage { get; set; }

        public void CreateNewImage(int width, int height, Color background)
        {
            CurrentImage = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(CurrentImage))
            {
                g.Clear(background);
            }
            MessageBox.Show("Neues Bild erstellt (in ImageManager)");
        }

        // Später: Methoden für Save/Load/Filter hinzufügen
    }
}
