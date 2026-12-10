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
            

        }

        private void Form1_KeyPress (object sender, KeyPressEventArgs e)
        {

        }
        //private CR C;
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

            Icon = 主图标; object a = new object(),b = new object();
            RTY.CM.Equals(a, b);
        }







        private void button2_Click (object sender, EventArgs e)
        {
           
        }
    }
}
