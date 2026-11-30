using System;
using System.Windows.Forms;
using static System.Windows.Forms.Application;

namespace RTY
{
    internal static class Program
    {
        internal static Form F静钟;
        [STAThread]
        internal static void Main () { EnableVisualStyles(); F静钟 = new 静钟(); Run(F静钟); }
    }
}
