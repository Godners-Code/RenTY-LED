using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test2
{
    public partial class Form1 : Form
    {
        public Form1 ()
        {
            InitializeComponent();
        }

        private void button1_Click (object sender, EventArgs e)
        {
            DateTime DTNow = DateTime.Now;
            点圈钟1.显示值.Value = DTNow;
            点圈钟1.重绘();

        }

        private void button2_Click (object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;
           
        }

        private void timer1_Tick (object sender, EventArgs e)
        {
            点圈钟1.Value = DateTime.Now;
            //点圈钟1.重绘();
        }
    }
}
