namespace test2
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose (bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent ()
        {
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.时差管1 = new RTY.时差管();
            this.大秒管1 = new RTY.大秒管();
            this.数码管1 = new RTY.数码管();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(394, 122);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(355, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "label1";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // 时差管1
            // 
            this.时差管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.时差管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.时差管1.Location = new System.Drawing.Point(12, 42);
            this.时差管1.Margin = new System.Windows.Forms.Padding(0);
            this.时差管1.Name = "时差管1";
            this.时差管1.Size = new System.Drawing.Size(238, 79);
            this.时差管1.TabIndex = 0;
            this.时差管1.快闪值 = false;
            this.时差管1.慢闪值 = false;
            this.时差管1.显示值 = System.TimeSpan.Parse("00:00:00");
            // 
            // 大秒管1
            // 
            this.大秒管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.大秒管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.大秒管1.Location = new System.Drawing.Point(91, 187);
            this.大秒管1.Margin = new System.Windows.Forms.Padding(0);
            this.大秒管1.Name = "大秒管1";
            this.大秒管1.Size = new System.Drawing.Size(260, 65);
            this.大秒管1.TabIndex = 3;
            this.大秒管1.快闪值 = false;
            this.大秒管1.慢闪值 = false;
            this.大秒管1.显示值 = System.TimeSpan.Parse("00:00:00");
            // 
            // 数码管1
            // 
            this.数码管1.DarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.数码管1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.数码管1.Location = new System.Drawing.Point(394, 174);
            this.数码管1.Margin = new System.Windows.Forms.Padding(0);
            this.数码管1.Name = "数码管1";
            this.数码管1.Size = new System.Drawing.Size(94, 160);
            this.数码管1.TabIndex = 4;
            this.数码管1.显示值 = "空";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.数码管1);
            this.Controls.Add(this.大秒管1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.时差管1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private RTY.时差管 时差管1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        private RTY.大秒管 大秒管1;
        private RTY.数码管 数码管1;
    }
}

