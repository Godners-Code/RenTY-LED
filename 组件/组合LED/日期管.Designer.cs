using System;
using System.Drawing;
using static RTY.C静态;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    partial class 日期管
    {
        private 数码管 Y1, Y2, Y3, Y4, M1, M2, D1, D2; private 横杠管 W1, W2;
        private 数码管[] 数码管组 ; private 横杠管[] 横杠管组;
        private void 定义子控件 ()
        {
            Y1 = new 数码管(); Y2 = new 数码管(); Y3 = new 数码管(); Y4 = new 数码管();
            M1 = new 数码管(); M2 = new 数码管(); D1 = new 数码管(); D2 = new 数码管();
            W1 = new 横杠管(); W2 = new 横杠管(); 横杠管组 = new 横杠管[] { W1, W2 };
            数码管组 = new 数码管[] { Y1, Y2, Y3, Y4, M1, M2, D1, D2 };
        }
        private void 构造子控件 ()
        {
            Y1.Location = new Point(10, 10); Y1.Name = "Y1"; Y1.Size = 常量.默认数码管大小;
            Y2.Location = new Point(80, 10); Y2.Name = "Y2"; Y2.Size = 常量.默认数码管大小;
            Y3.Location = new Point(150, 10); Y3.Name = "Y3"; Y3.Size = 常量.默认数码管大小;
            Y4.Location = new Point(220, 10); Y4.Name = "Y4"; Y4.Size = 常量.默认数码管大小;
            M1.Location = new Point(330, 10); M1.Name = "M1"; M1.Size = 常量.默认数码管大小;
            M2.Location = new Point(400, 10); M2.Name = "M2"; M2.Size = 常量.默认数码管大小;
            D1.Location = new Point(510, 10); D1.Name = "D1"; D1.Size = 常量.默认数码管大小;
            D2.Location = new Point(580, 10); D2.Name = "D2"; D2.Size = 常量.默认数码管大小;
            W1.Location = new Point(290, 10); W1.Name = "W1"; W1.Size = 常量.默认间隔管大小;
            W2.Location = new Point(470, 10); W2.Name = "W2"; W2.Size = 常量.默认间隔管大小;
            Controls.Add(Y1); Controls.Add(Y2); Controls.Add(Y3); Controls.Add(Y4);
            Controls.Add(M1); Controls.Add(M2); Controls.Add(D1); Controls.Add(D2);
            Controls.Add(W1); Controls.Add(W2);
        }
        private void 构造父控件 ()
        {
            Margin = 无间距; Padding = 无间距; Name = "日期管"; Size = 常量.默认大小;
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            ForeColor = 默认亮色; DarkColor = 默认暗色; BackColor = 默认背色;
            显示值 = 零时钟; 亮间隔 = false;
        }
        private void 构造 () { 定义子控件(); 构造子控件(); 构造父控件(); }
    }
}
