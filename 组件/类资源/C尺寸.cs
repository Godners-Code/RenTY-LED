using System;
using System.Drawing;
using System.Windows.Forms;
using static RTY.CM.MT;
using static RTY.CM.ZV;

namespace RTY
{
    internal class C尺寸
    {
        private readonly Control C; private readonly Size 父尺寸 = 零大小;
        private readonly Int32 数量;
        private readonly Control[] 控件组; private readonly Rectangle[] 原边界;
        public C尺寸 (Control 父控件)
        {
            C = 父控件; 父尺寸 = C.ClientSize; 数量 = C.Controls.Count;
            控件组 = new Control[数量]; 原边界 = new Rectangle[数量];
            for (Int32 I = 0; I < 数量; I++) { 控件组[I] = C.Controls[I]; 原边界[I] = 控件组[I].Bounds; }
            调整子控件尺寸(); C.SizeChanged += (O, E) => 调整子控件尺寸();
        }
        private Rectangle 新边界 (Rectangle R)
        {
            Single KX = (Single)C.ClientSize.Width / 父尺寸.Width;
            Single KY = (Single)C.ClientSize.Height / 父尺寸.Height;
            return new Rectangle(IR(R.X * KX), IR(R.Y * KY), IR(R.Width * KX), IR(R.Height * KY));
        }
        private void 调整子控件尺寸 ()
        { for (Int32 I = 0; I < 数量; I++) 控件组[I].Bounds = 新边界(原边界[I]); }
    }
}
