using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static RTY.Properties.Resources;

namespace test2
{
    public partial class Form1 : Form
    {
        public Form1 ()
        {
            InitializeComponent();
        }
        TimeSpan ts = new TimeSpan(1,20,30);
        DateTime start;
        String S = "空0123456789_ABCDEFabcdef"; Int32 N = 0;
        private void button1_Click (object sender, EventArgs e)
        {
            //start = DateTime.Now;
            //时差管1.显示值 = ts;
            //时差管1.快闪值 = true;
            //时差管1.慢闪值 = true;
            //timer1.Enabled = !timer1.Enabled;
            //数码管1.显示值 =  S.Substring(N , 1);
            //label1.Text = $"[{N}] = {S.Substring(N , 1)}";
            //N = (N+1)%(S.Length);
            Icon = RTY.Properties.Resources.主图标;

        }

        private void timer1_Tick (object sender, EventArgs e)
        {
            TimeSpan ts1 = start + ts - DateTime.Now;
            时差管1.显示值 = ts1; 大秒管1.显示值 = ts1;
            Boolean 快闪值 = ts1.Milliseconds / 5 % 2 == 0;
            时差管1.快闪值 = 快闪值; 大秒管1.快闪值 = 快闪值;
            时差管1.慢闪值 = ts1.Milliseconds < 500;

        }

        private void Form1_KeyPress (object sender, KeyPressEventArgs e)
        {

        }
    }
}
