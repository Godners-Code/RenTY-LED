using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static RTY.C静态;
using static System.Windows.Forms.FormWindowState;

namespace RTY
{
    public partial class 倒数 : Form
    {
        public 倒数 () => 构造();
        private void 重绘 ()
        {
            foreach (单色灯 I in 顶灯组) I.重绘(); 按钮(); foreach (I单管 I in S管.Concat(V管).ToArray()) I.重绘();
        }
        private void 按钮 ()
        {
            Graphics G; G = 设置.CreateGraphics(); G.FillRegion(B图标, R设置);
            G = 开始.CreateGraphics(); G.FillRegion(B图标, R开始);
            G = 停止.CreateGraphics(); G.FillRegion(B图标, R停止); G.Dispose();
        }
        private void 退出C () => Application.Exit();
        private void 最小C () => WindowState = Minimized;
        private void 顶层C () { TopMost = !TopMost; 顶层.显示值 = 间隔字(TopMost); }
        private Boolean 正在设置 = false; Int32 设置值 = 0, 临时值 = 0; private DateTime 开始时间;
        private void 开始设置 () { 临时值 = 0; S显示值(临时值, "_"); }
        private void 结束设置 () { 设置值 = 临时值; 临时值 = 0; 正在设置 = false; S显示值(设置值); }
        private void 设置C () { 正在设置 = !正在设置; if (正在设置) 开始设置(); else 结束设置(); }
        private void 开始C ()
        { if (掐表.Enabled || 正在设置 || 设置值 == 0) return; 开始时间 = DateTime.Now; 掐表.Enabled = true; }
        private void 停止C ()
        { if (!掐表.Enabled || 正在设置 || 设置值 == 0) return; 掐表.Enabled = false; }
        private void 掐表T ()
        {
            Int32 剩余时差 = Math.Max(设置值 - (Int32)(DateTime.Now - 开始时间).TotalSeconds, 0);
            V显示值(剩余时差); if (剩余时差 == 0) 掐表.Enabled = false;
        }
    }
}
