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

namespace test
{
    public partial class Form1 : Form
    {
        #region 不想看
        private void InitializeComponent ()
        {
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.底点管1 = new RTY.底点管();
            this.米字管2 = new RTY.米字管();
            this.横杠管2 = new RTY.横杠管();
            this.单色灯1 = new RTY.单色灯();
            this.冒号管1 = new RTY.冒号管();
            this.米字管1 = new RTY.米字管();
            this.横杠管1 = new RTY.横杠管();
            this.时间管1 = new RTY.时间管();
            this.日期管1 = new RTY.日期管();
            this.数码管1 = new RTY.数码管();
            this.毫秒管1 = new RTY.毫秒管();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(213, 52);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(78, 12);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 21);
            this.numericUpDown1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(76, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "label1";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 345;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // 底点管1
            // 
            this.底点管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.底点管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.底点管1.Location = new System.Drawing.Point(33, 133);
            this.底点管1.Margin = new System.Windows.Forms.Padding(0);
            this.底点管1.Name = "底点管1";
            this.底点管1.Size = new System.Drawing.Size(33, 166);
            this.底点管1.TabIndex = 21;
            this.底点管1.显示值 = "空";
            // 
            // 米字管2
            // 
            this.米字管2.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.米字管2.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.米字管2.Location = new System.Drawing.Point(78, 133);
            this.米字管2.Margin = new System.Windows.Forms.Padding(0);
            this.米字管2.Name = "米字管2";
            this.米字管2.Size = new System.Drawing.Size(56, 117);
            this.米字管2.TabIndex = 18;
            this.米字管2.显示值 = "空";
            // 
            // 横杠管2
            // 
            this.横杠管2.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.横杠管2.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.横杠管2.Location = new System.Drawing.Point(258, 193);
            this.横杠管2.Margin = new System.Windows.Forms.Padding(0);
            this.横杠管2.Name = "横杠管2";
            this.横杠管2.Size = new System.Drawing.Size(116, 106);
            this.横杠管2.TabIndex = 15;
            this.横杠管2.显示值 = "空";
            // 
            // 单色灯1
            // 
            this.单色灯1.DarkColor = System.Drawing.Color.Yellow;
            this.单色灯1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.单色灯1.Location = new System.Drawing.Point(225, 256);
            this.单色灯1.Margin = new System.Windows.Forms.Padding(0);
            this.单色灯1.Name = "单色灯1";
            this.单色灯1.Size = new System.Drawing.Size(10, 10);
            this.单色灯1.TabIndex = 14;
            this.单色灯1.显示值 = "空";
            // 
            // 冒号管1
            // 
            this.冒号管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.冒号管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.冒号管1.Location = new System.Drawing.Point(390, 189);
            this.冒号管1.Margin = new System.Windows.Forms.Padding(0);
            this.冒号管1.Name = "冒号管1";
            this.冒号管1.Size = new System.Drawing.Size(10, 110);
            this.冒号管1.TabIndex = 13;
            this.冒号管1.显示值 = "空";
            // 
            // 米字管1
            // 
            this.米字管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.米字管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.米字管1.Location = new System.Drawing.Point(116, 189);
            this.米字管1.Margin = new System.Windows.Forms.Padding(0);
            this.米字管1.Name = "米字管1";
            this.米字管1.Size = new System.Drawing.Size(71, 114);
            this.米字管1.TabIndex = 11;
            this.米字管1.显示值 = "空";
            // 
            // 横杠管1
            // 
            this.横杠管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.横杠管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.横杠管1.Location = new System.Drawing.Point(289, 201);
            this.横杠管1.Margin = new System.Windows.Forms.Padding(0);
            this.横杠管1.Name = "横杠管1";
            this.横杠管1.Size = new System.Drawing.Size(30, 110);
            this.横杠管1.TabIndex = 15;
            this.横杠管1.显示值 = "空";
            // 
            // 时间管1
            // 
            this.时间管1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.时间管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.时间管1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.时间管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.时间管1.Location = new System.Drawing.Point(194, 94);
            this.时间管1.Margin = new System.Windows.Forms.Padding(0);
            this.时间管1.Name = "时间管1";
            this.时间管1.Size = new System.Drawing.Size(317, 46);
            this.时间管1.TabIndex = 22;
            this.时间管1.亮间隔 = false;
            this.时间管1.显示值 = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // 日期管1
            // 
            this.日期管1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.日期管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.日期管1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.日期管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.日期管1.Location = new System.Drawing.Point(33, 325);
            this.日期管1.Margin = new System.Windows.Forms.Padding(0);
            this.日期管1.Name = "日期管1";
            this.日期管1.Size = new System.Drawing.Size(283, 93);
            this.日期管1.TabIndex = 23;
            this.日期管1.亮间隔 = false;
            this.日期管1.显示值 = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // 数码管1
            // 
            this.数码管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.数码管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.数码管1.Location = new System.Drawing.Point(442, 189);
            this.数码管1.Margin = new System.Windows.Forms.Padding(0);
            this.数码管1.Name = "数码管1";
            this.数码管1.Size = new System.Drawing.Size(60, 110);
            this.数码管1.TabIndex = 24;
            this.数码管1.显示值 = "空";
            // 
            // 毫秒管1
            // 
            this.毫秒管1.BackColor = System.Drawing.Color.Black;
            this.毫秒管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.毫秒管1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.毫秒管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.毫秒管1.Location = new System.Drawing.Point(367, 337);
            this.毫秒管1.Margin = new System.Windows.Forms.Padding(0);
            this.毫秒管1.Name = "毫秒管1";
            this.毫秒管1.Size = new System.Drawing.Size(122, 70);
            this.毫秒管1.TabIndex = 25;
            this.毫秒管1.亮间隔 = true;
            this.毫秒管1.显示值 = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(754, 440);
            this.Controls.Add(this.毫秒管1);
            this.Controls.Add(this.数码管1);
            this.Controls.Add(this.日期管1);
            this.Controls.Add(this.时间管1);
            this.Controls.Add(this.底点管1);
            this.Controls.Add(this.米字管2);
            this.Controls.Add(this.横杠管2);
            this.Controls.Add(this.单色灯1);
            this.Controls.Add(this.冒号管1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        private Button button1;
        private NumericUpDown numericUpDown1;
        private Label label1;
        private Timer timer1;
        private IContainer components;
        
        private RTY.米字管 米字管1;
        private RTY.冒号管 冒号管1;
        private RTY.横杠管 横杠管1;
        private RTY.横杠管 横杠管2;
        private RTY.米字管 米字管2;
        private RTY.底点管 底点管1;
        private RTY.时间管 时间管1;
        private RTY.日期管 日期管1;
        private RTY.数码管 数码管1;
        private RTY.毫秒管 毫秒管1;
        private RTY.单色灯 单色灯1;
        #endregion
        public Form1 ()
        {
            InitializeComponent();
        }
        //internal const String 显示范围 = "1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        //internal const String 显示范围 = "* .,/\\-|<>{}'\"+=";
        private const String 米 = "空*.,/\\-|<>{}'\"+=0123456789AaBbCcDdEeFfGgHhIiJjKkLlMmNnOoPpQqRrSsTtUuVvWwXxYyZz";
        private Int32 N=0, M = 0;
        private void button1_Click (object sender, EventArgs e)
        {
            //label1.Text = $"{时间管1.显示值}\n{时间管1.亮冒号}";

            //数码管1.显示值 = N % 10;
            //冒号管1.显示值 = N % 2;

            冒号管1.显示值 = "亮";
            横杠管2.显示值 = "亮";
            单色灯1.显示值 = "亮";
 
            米字管2.显示值 = "W";
            底点管1.显示值 = "亮";
            //毫秒管1.显示值 = DateTime.Now;
            //label1.Text = $"{毫秒管1.显示值.Millisecond}";

            底点管1.BackColor = Color.Yellow;
            时间管1.ForeColor = Color.Yellow;
            时间管1.BackColor = Color.White;
            时间管1.DarkColor = Color.Gray;
            //单色灯1.ForeColor = Color.Yellow;            
            //单色灯1.显示值 = N % 2;
            //横杠管1.显示值 = N % 2;
            //时间管1.显示值 = DateTime.Now;
            //日期管1.亮横杠 = !日期管1.亮横杠;
            //日期管1.显示值 = DateTime.Now;
            //String a = "";
            //label1.Text = $"[{M}]{显示范围.Substring(M, 1)}";
            ////米字管1.显示值 = " ";
            //米字管1.显示值 = 显示范围.Substring(M, 1);
            //M = (M + 1) % 16;
            //timer1.Enabled = !timer1.Enabled;
            //if (横杠管2.显示值 == "灭") 横杠管2.显示值 = "亮"; else 横杠管2.显示值 = "灭";
            //米字管2.显示值 = 米[(N++ % 78)].ToString();
            //时间管1.ForeColor = Color.Yellow;
            //时间管1.DarkColor = Color.Green;
            //时间管1.BackColor = Color.Red;

            //日期管2.ForeColor = Color.Yellow;
            //日期管2.DarkColor = Color.Green;
            //日期管2.BackColor = Color.Red;
        }

        private void timer1_Tick (object sender, EventArgs e)
        {
            //时间管1.显示值 = DateTime.Now;
            //Debug.WriteLine($"N={N}, N % 2 = {N % 2}");
            //时间管1.亮冒号 = (N++ % 2 == 1) ? true : false;
            //label1.Text = $"{时间管1.显示值}\n{时间管1.亮冒号}";
            //米字管1.显示值 = (DateTime.Now.Second % 10).ToString();
            DateTime DTNow = DateTime.Now;
            时间管1.显示值 = DTNow;
            时间管1.亮间隔 = DTNow.Millisecond < 500;
            日期管1.显示值 = DTNow;
            日期管1.亮间隔 = DTNow.Millisecond > 500;
            毫秒管1.显示值 = DTNow;
            label1.Text = DTNow.Millisecond.ToString();
            
        }
    }
}
