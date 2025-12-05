using System;
using System.Windows.Forms;

namespace HEMODYNAMIC_CONTROL
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Menjalankan Form1 yang ada di namespace HEMODYNAMIC_CONTROL
            Application.Run(new Form1());
        }
    }
}