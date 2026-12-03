using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static RTY.C静态;
using static System.Windows.Forms.FormBorderStyle;
using static RTY.Properties.Resources;

namespace RTY
{
    partial class 计时
    {
        private 单色灯 退出, 最小, 顶层, 开始, 暂停, 停止;
        private 时差管 带分钟; private 大秒管 只有秒; private Timer 掐表;
        private I单管[] 单管组; private I时差[] 时差组;

        private readonly Size 灯大小 = new Size(20, 20), 管大小 = new Size(208, 52);
        private void 定义控件 ()
        {
            退出 = new 单色灯(); 最小 = new 单色灯(); 顶层 = new 单色灯();
            开始 = new 单色灯(); 暂停 = new 单色灯(); 停止 = new 单色灯();
            带分钟 = new 时差管(); 只有秒 = new 大秒管(); 掐表 = new Timer();
            单管组 = new I单管[] { 退出, 最小, 顶层, 开始, 暂停, 停止 };
            时差组 = new I时差[] { 带分钟, 只有秒 };
        }
        private Color CFA (Int32 Red, Int32 Green, Int32 Blue) => Color.FromArgb(Red, Green, Blue);
        private void 构造控件 ()
        {
            退出.Location = new Point(10, 10); 退出.Name = "退出"; 退出.Size = 灯大小;
            最小.Location = new Point(40, 10); 最小.Name = "最小化"; 最小.Size = 灯大小;
            顶层.Location = new Point(70, 10); 顶层.Name = "顶层显示"; 顶层.Size = 灯大小;
            开始.Location = new Point(138, 10); 开始.Name = "开始"; 开始.Size = 灯大小;
            暂停.Location = new Point(168, 10); 暂停.Name = "暂停"; 暂停.Size = 灯大小;
            停止.Location = new Point(198, 10); 停止.Name = "停止"; 停止.Size = 灯大小;
            只有秒.Location = new Point(10, 102); 只有秒.Name = "只有秒"; 只有秒.Size = 管大小;
            带分钟.Location = new Point(10, 40); 带分钟.Name = "带分钟"; 带分钟.Size = 管大小;
            Controls.Add(开始); Controls.Add(暂停); Controls.Add(停止); Controls.Add(带分钟);
            Controls.Add(退出); Controls.Add(最小); Controls.Add(顶层); Controls.Add(只有秒);
            掐表.Interval = 10;
        }
        private void 双显示 (TimeSpan TSNow) { 只有秒.显示值 = TSNow; 带分钟.显示值 = TSNow; }
        private void 定义颜色 ()
        {
            退出.ForeColor = CFA(255, 0, 0); 最小.ForeColor = CFA(255, 255, 0);
            顶层.ForeColor = CFA(0, 255, 0); 顶层.DarkColor = CFA(0, 64, 0);
            停止.ForeColor = CFA(255, 0, 255); 暂停.ForeColor = CFA(255, 128, 0);
            开始.ForeColor = CFA(0, 255, 255); 双显示(零时差);
            带分钟.快闪值 = true; 带分钟.慢闪值 = true; 只有秒.快闪值 = true;
            foreach (I单管 I in 单管组) I.显示值 = "亮"; 顶层.显示值 = "灭";
        }
        private void 添加事件 ()
        {
            退出.Click += new EventHandler((O, E) => 退出C());
            最小.Click += new EventHandler((O, E) => 最小C());
            顶层.Click += new EventHandler((O, E) => 顶层C());
            开始.Click += new EventHandler((O, E) => 开始C());
            暂停.Click += new EventHandler((O, E) => 暂停C());
            停止.Click += new EventHandler((O, E) => 停止C());
            掐表.Tick += new EventHandler((O, E) => 掐表T());
            Paint += new PaintEventHandler((O, E) => 重绘());
        }
        private void 构造窗体 ()
        {
            BackColor = CFA(0, 0, 0); ClientSize = new Size(228, 164); FormBorderStyle = None;
            Icon = 计时ICON; ImeMode = ImeMode.Disable; Name = "计时"; Opacity = 0.7D; Text = "计时";
        }
        private Region R开始, R暂停, R停止; private Brush B绘图;
        private void 绘图区 ()
        {
            R开始 = new Region(); R暂停 = new Region(); R停止 = new Region();
            R开始.MakeEmpty(); R暂停.MakeEmpty(); R停止.MakeEmpty();
            GraphicsPath GP = new GraphicsPath();
            GP.AddPolygon(new PointF[] { new PointF(5.83F, 5.83F),
                new PointF(5.83F, 14.17F), new PointF(14.17F, 10F) });
            R开始.Union(GP); B绘图 = new SolidBrush(CFA(64, 64, 64));
            R暂停.Union(new RectangleF(5.83F, 5.83F, 2.78F, 8.33F));
            R暂停.Union(new RectangleF(11.39F, 5.83F, 2.78F, 8.33F));
            R停止.Union(new RectangleF(5.83F, 5.83F, 8.33F, 8.33F));
        }
        private void 构建 () { 定义控件(); 构造控件(); 定义颜色(); 添加事件(); 鼠标事件(); 构造窗体(); 绘图区(); }
    }
}
