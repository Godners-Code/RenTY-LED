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
using static RTY.CM.RX;
//using static RTY.Properties.RX;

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


        private void timer1_Tick (object sender, EventArgs e)
        {
            DateTime DTNow = DateTime.Now;
            点圈钟1.显示值.Value = DTNow; 点圈钟1.重绘();
            
            label1.Text = DTNow.ToString();
        }

        private void Form1_KeyPress (object sender, KeyPressEventArgs e)
        {

        }
        private String C;
        //private void writeCR()
        //{
        //    textBox1.Text = $"{C.Red},{C.Green},{C.Blue}";
        //    textBox2.Text = $"{C.Cyan},{C.Megenta},{C.Yellow},{C.Black}";
        //    textBox3.Text = $"{C.Luminance},{C.ChromaU},{C.ChromaV}";
        //    textBox4.Text = $"{C.Hue},{C.Saturation},{C.Lightness}";
        //    textBox5.Text = $"{C.Luma},{C.AxisA},{C.AxisB}";
        //}
        private void button1_Click (object sender, EventArgs e)
        {
            timer1.Enabled = true;
            //Icon = 主图标; object a = new object(),b = new object();

            //test(1, 2, 3, 4, 4, 5, 6, 6, 3, 34, 22);
            Single r = 0.5F;
            //Debug.WriteLine($"0=[{点圈钟1.点(r, 0)}], 15=[{点圈钟1.点(r, 15)}], 30=[{点圈钟1.点(r, 30)}],45=[{点圈钟1.点(r, 45)}]");
            //Debug.WriteLine(点圈钟1.秒环());
            //Debug.WriteLine(点圈钟1.点(0F,// 8F, 12));
            //DateTime DTNow = DateTime.Now;
            //点圈钟1.显示值 = DTNow;
            //label1.Text = DTNow.Millisecond.ToString(); ;
        }
        private void test (params Int32[] a)
        {
            Debug.WriteLine(a.Length);
        }
        




        private void button2_Click (object sender, EventArgs e)
        {
            点圈钟1.元素组[3].颜色 = Color.Yellow;
        }

        private void 点圈钟1_SizeChanged (object sender, EventArgs e)
        {

        }
    }
}
