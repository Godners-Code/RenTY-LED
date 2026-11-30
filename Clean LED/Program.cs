using System;
using System.Windows.Forms;
using static System.Windows.Forms.Application;

namespace RTY
{
    internal static class Program
    {
        internal static Form FormMain;
        [STAThread]
        internal static void Main () { EnableVisualStyles(); FormMain = new WinMain(); Run(FormMain); }
    }
}
