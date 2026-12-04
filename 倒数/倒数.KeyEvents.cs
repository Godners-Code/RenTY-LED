using System;
using System.Windows.Forms;
using static RTY.CM.CV;

namespace RTY
{
    partial class 倒数
    {
        private void 按键事件S (Control C) => C.KeyPress += (O, E) => 按键事件(E);
        private void 按键事件M (Control CP) { foreach (Control C in CP.Controls) 按键事件S(C); }
        private void 按键事件 (KeyPressEventArgs E)
        { if (!正在设置) return; if (是数字(E)) 按数(E.KeyChar); if (是回车(E)) 结束设置(); }
        private Boolean 是数字 (KeyPressEventArgs E) => Char.IsDigit(E.KeyChar);
        private Boolean 是回车 (KeyPressEventArgs E) => (Keys)E.KeyChar == Keys.Enter;
        private void 按数 (Char C)
        { 临时值 = 临时值 * 10 + C2I(C); S显示值(临时值, "_"); if (临时值 > 1000) 结束设置(); }
        private void S显示值 (Int32 数, String 前导 = "0")
        {
            S1.显示值 = 前导; S2.显示值 = 前导; S3.显示值 = 前导; S4.显示值 = 前导;
            if (数 > 0) S4.显示值 = 右位字(数, 1); if (数 > 10) S3.显示值 = 右位字(数, 2);
            if (数 > 100) S2.显示值 = 右位字(数, 3); if (数 > 1000) S1.显示值 = 右位字(数, 4);
        }
        private void V显示值 (Int32 数)
        {
            V1.显示值 = "0"; V2.显示值 = "0"; V3.显示值 = "0"; V4.显示值 = "0";
            if (数 > 0) V4.显示值 = 右位字(数, 1); if (数 > 10) V3.显示值 = 右位字(数, 2);
            if (数 > 100) V2.显示值 = 右位字(数, 3); if (数 > 1000) V1.显示值 = 右位字(数, 4);
        }
    }
}
