using System;
using System.Windows.Forms;
using static System.Windows.Forms.Application;

namespace RTY
{
    internal static class Program
    {
        internal static Form F倒数;
        [STAThread]
        static void Main () { EnableVisualStyles(); F倒数 = new 倒数(); Run(F倒数); }
    }
}
