using System;
using System.Drawing;
using System.Windows.Forms;

namespace RTY
{
    internal class C组合
    {
        internal readonly Int32 默认宽度, 默认高度;
        internal readonly Size 默认大小, 默认数码管大小, 默认间隔管大小;
        internal C组合 (Int32 宽度, Int32 高度,
            Int32 数码管宽度, Int32 数码管高度, Int32 间隔管宽度, Int32 间隔管高度)
        {
            默认宽度 = 宽度; 默认高度 = 高度; 默认大小 = new Size((Int32)宽度, (Int32)高度);
            默认数码管大小 = new Size(数码管宽度, 数码管高度);
            默认间隔管大小 = new Size(间隔管宽度, 间隔管高度);
        }
        internal void 变色 (Control 控件, C颜色 颜色)
        {            
            foreach (I颜色 I in 控件.Controls)
            { I.BackColor = 颜色.背色; I.ForeColor = 颜色.亮色; I.DarkColor = 颜色.暗色; }
        }
    }
}
