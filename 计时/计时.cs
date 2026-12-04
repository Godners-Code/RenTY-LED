using System;
using System.Drawing;
using System.Windows.Forms;
using static RTY.C静态;
using static RTY.CM.ZV;
using static RTY.CM.ST;
using static RTY.CM.CV;

namespace RTY
{
    public partial class 计时 : Form
    {
        public 计时 () => 构造();
        private void 重绘 ()
        { foreach (I单管 I in 单管组) I.重绘(); foreach (I时差 I in 时差组) I.重绘(); 按钮(); }
        private void 按钮 ()
        {
            Graphics G; G = 开始.CreateGraphics(); G.FillRegion(B绘图, R开始);
            G = 暂停.CreateGraphics(); G.FillRegion(B绘图, R暂停);
            G = 停止.CreateGraphics(); G.FillRegion(B绘图, R停止); G.Dispose();
        }
        private void 退出C () => Application.Exit();
        private void 最小C () => WindowState = 最小化;
        private void 顶层C () { TopMost = !TopMost; 顶层.显示值 = 间隔字(TopMost); }
        private DateTime 开始时间; private TimeSpan 累计时间;
        private void 开始C ()
        {
            if (掐表.Enabled) return; 掐表.Enabled = true;
            开始时间 = 现在 - (累计时间 == 零时差 ? 零时差 : 累计时间);            
        }
        private void 暂停C ()
        {
            if (累计时间 == 零时差) return; 掐表.Enabled = !掐表.Enabled;
            if (掐表.Enabled) 开始时间 = 现在 - 累计时间;
        }
        private void 停止C () { 掐表.Enabled = false; 累计时间 = 零时差; 双显示(零时差); }
        private void 掐表T ()
        {
            DateTime 当前时间 = 现在; 累计时间 = 当前时间 - 开始时间; 双显示(累计时间);
            Boolean 快闪值 = I2B(当前时间.Millisecond / 100 % 2);
            带分钟.慢闪值 = I2B(当前时间.Second % 2); 带分钟.快闪值 = 快闪值; 只有秒.快闪值 = 快闪值;
        }
    }
}
