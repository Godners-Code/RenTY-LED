using RTY;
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
            Debug.WriteLine(点圈钟1.元素组[3].宽度);
            点圈钟1.比例.全局线宽比例 =0.5F;
            点圈钟1.重绘();
            Debug.WriteLine(点圈钟1.元素组[3].宽度);

        }

        private void button2_Click (object sender, EventArgs e)
        {
            timer1.Interval = 50;
            timer1.Enabled = !timer1.Enabled;
            //点圈钟1.元素组[9].显示 = false;
        }

        private void timer1_Tick (object sender, EventArgs e)
        {
            点圈钟1.Value = DateTime.Now;
            //点圈钟1.重绘();
        }
    }
}
