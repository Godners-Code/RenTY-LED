using System;
using System.Windows.Forms;
using static System.Windows.Forms.Application;

namespace RTY
{
    internal static class Program
    {
        internal static Form F计时;
        [STAThread]
        static void Main () { EnableVisualStyles(); F计时 = new 计时(); Run(F计时); }
    }
}
