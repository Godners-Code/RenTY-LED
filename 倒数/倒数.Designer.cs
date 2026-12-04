using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using static RTY.Properties.Resources;
using static System.Windows.Forms.FormBorderStyle;

namespace RTY
{
    partial class 倒数
    {
        private 单色灯 退出, 最小, 顶层, 设置, 停止, 开始;
        private Panel S, V; private 冒号管 SC, VC; private 米字管 ST, VT;
        private 数码管 S1, S2, S3, S4, V1, V2, V3, V4; private Timer 掐表;
        private I单管[] S管, V管; private I颜色[] S色, V色; private 数码管[] 数码管组; private 单色灯[] 顶灯组;
        private readonly Size 灯大小 = new Size(20, 20), T大小 = new Size(50, 75),
            C大小 = new Size(5, 75), 管大小 = new Size(45, 75), 框大小 = new Size(275, 75);
        private void 定义控件 ()
        {
            退出 = new 单色灯(); 最小 = new 单色灯(); 顶层 = new 单色灯();
            设置 = new 单色灯(); 开始 = new 单色灯(); 停止 = new 单色灯();
            S = new Panel(); V = new Panel(); SC = new 冒号管(); VC = new 冒号管();
            S1 = new 数码管(); S2 = new 数码管(); S3 = new 数码管(); S4 = new 数码管();
            V1 = new 数码管(); V2 = new 数码管(); V3 = new 数码管(); V4 = new 数码管();
            ST = new 米字管(); VT = new 米字管(); 掐表 = new Timer();
            顶灯组 = new 单色灯[] { 退出, 最小, 顶层, 设置, 开始, 停止 };
            S管 = new I单管[] { SC, ST, S1, S2, S3, S4 }; V管 = new I单管[] { VC, VT, V1, V2, V3, V4 };
            S色 = new I颜色[] { SC, ST, S1, S2, S3, S4 }; V色 = new I颜色[] { VC, VT, V1, V2, V3, V4 };
            数码管组 = new 数码管[] { S1, S2, S3, S4, V1, V2, V3, V4 };
        }
        private void 构造顶灯 ()
        {
            退出.Location = new Point(10, 10); 退出.Name = "退出"; 退出.Size = 灯大小;
            最小.Location = new Point(40, 10); 最小.Name = "最小"; 最小.Size = 灯大小;
            顶层.Location = new Point(70, 10); 顶层.Name = "顶层"; 顶层.Size = 灯大小;
            开始.Location = new Point(235, 10); 开始.Name = "开始"; 开始.Size = 灯大小;
            停止.Location = new Point(265, 10); 停止.Name = "停止"; 停止.Size = 灯大小;
            设置.Location = new Point(205, 10); 设置.Name = "设置"; 设置.Size = 灯大小;
            Controls.Add(退出); Controls.Add(最小); Controls.Add(顶层);
            Controls.Add(设置); Controls.Add(开始); Controls.Add(停止);
        }
        private void 构造设置 ()
        {
            S.Location = new Point(10, 40); S.Name = "S"; S.Size = 框大小;
            ST.Location = new Point(0, 0); ST.Name = "ST"; ST.Size = T大小;
            SC.Location = new Point(55, 0); SC.Name = "SC"; SC.Size = C大小;
            S1.Location = new Point(65, 0); S1.Name = "S1"; S1.Size = 管大小;
            S2.Location = new Point(120, 0); S2.Name = "S2"; S2.Size = 管大小;
            S3.Location = new Point(175, 0); S3.Name = "S3"; S3.Size = 管大小;
            S4.Location = new Point(230, 0); S4.Name = "S4"; S4.Size = 管大小;
            S.Controls.Add(S1); S.Controls.Add(S2); S.Controls.Add(S3); S.Controls.Add(S4);
            S.Controls.Add(ST); S.Controls.Add(SC); Controls.Add(S);
        }
        private void 构造显示 ()
        {
            V.Location = new Point(10, 125); V.Name = "V"; V.Size = 框大小;
            VT.Location = new Point(0, 0); VT.Name = "VT"; VT.Size = T大小;
            VC.Location = new Point(55, 0); VC.Name = "VC"; VC.Size = C大小;
            V1.Location = new Point(65, 0); V1.Name = "V1"; V1.Size = 管大小;
            V2.Location = new Point(120, 0); V2.Name = "V2"; V2.Size = 管大小;
            V3.Location = new Point(175, 0); V3.Name = "V3"; V3.Size = 管大小;
            V4.Location = new Point(230, 0); V4.Name = "V4"; V4.Size = 管大小;
            V.Controls.Add(V1); V.Controls.Add(V2); V.Controls.Add(V3); V.Controls.Add(V4);
            V.Controls.Add(VT); V.Controls.Add(VC); Controls.Add(V);
        }
        private Color CFA (Int32 Red, Int32 Green, Int32 Blue) => Color.FromArgb(Red, Green, Blue);
        private void 定义颜色 ()
        {
            退出.ForeColor = CFA(255, 0, 0); 最小.ForeColor = CFA(255, 255, 0);
            顶层.ForeColor = CFA(0, 255, 0); 顶层.DarkColor = CFA(0, 64, 0);
            设置.ForeColor = CFA(0, 255, 255); 设置.DarkColor = CFA(0, 64, 64);
            开始.ForeColor = CFA(255, 128, 0); 停止.ForeColor = CFA(255, 0, 255);
            foreach (I颜色 I in S色) { I.ForeColor = CFA(0, 255, 0); I.DarkColor = CFA(0, 64, 0); }
            foreach (I颜色 I in V色) { I.ForeColor = CFA(255, 0, 0); I.DarkColor = CFA(64, 0, 0); }
        }
        private void 初始显示 ()
        {
            foreach (单色灯 I in 顶灯组) I.显示值 = "亮"; SC.显示值 = "亮"; ST.显示值 = "S";
            foreach (数码管 I in 数码管组) I.显示值 = "0"; VC.显示值 = "亮"; VT.显示值 = "V";
        }
        private void 添加事件 ()
        {
            退出.Click += (O, E) => 退出C(); 最小.Click += (O, E) => 最小C();
            顶层.Click += (O, E) => 顶层C(); 设置.Click += (O, E) => 设置C();
            开始.Click += (O, E) => 开始C(); 停止.Click += (O, E) => 停止C();
            Paint += (O, E) => 重绘(); 掐表.Tick += (O, E) => 掐表T();
        }
        private void 定义鼠标 () { 鼠标事件S(this); 鼠标事件M(this); 鼠标事件M(S); 鼠标事件M(V); }
        private void 定义按键 () { 按键事件S(this); 按键事件M(this); 按键事件M(S); 按键事件M(V); }
        private void 构造窗体 ()
        {
            掐表.Enabled = false; 掐表.Interval = 400;
            BackColor = CFA(0, 0, 0); ClientSize = new Size(295, 210); FormBorderStyle = None;
            Icon = 倒数ICON; ImeMode = ImeMode.Disable; Name = "倒数"; Text = "倒数"; TopMost = true;
        }
        private Region R设置, R开始, R停止; private Brush B图标;
        private void 预制图标 ()
        {
            R设置 = new Region(); R开始 = new Region(); R停止 = new Region();
            R设置.MakeEmpty(); R开始.MakeEmpty(); R停止.MakeEmpty(); GraphicsPath GP;
            GP = new GraphicsPath(); GP.AddEllipse(4.79F, 4.79F, 10.42F, 10.42F); R设置.Union(GP);
            GP = new GraphicsPath(); GP.AddPolygon(new PointF[] { new PointF(5.83F, 5.83F),
                new PointF(5.83F, 14.17F), new PointF(14.17F, 10F) }); R开始.Union(GP);
            R停止.Union(new RectangleF(5.83F, 5.83F, 8.33F, 8.33F)); B图标 = new SolidBrush(CFA(64, 64, 64));
        }
        private void 构造 ()
        {
            定义控件(); 构造顶灯(); 构造设置(); 构造显示(); 定义颜色(); 初始显示(); 添加事件();
            定义鼠标(); 定义按键(); 构造窗体(); 预制图标();
        }
    }
}
