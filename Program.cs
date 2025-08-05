using System;
using System.Windows.Forms;

namespace ImageWiz
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            //Application.SetHighDpiMode(HighDpiMode.PerMonitorV2); // High-DPI aktivieren
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
