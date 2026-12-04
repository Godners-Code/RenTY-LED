using System.Drawing;
using System.Windows.Forms;
using static RTY.C静态;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    partial class 大秒管
    {
        private 数码管 S1, S2, S3, S4, F1, F2, F3; private 底点管 WF;
        private 数码管[] 数码管组;
        private void 定义子控件 ()
        {
            S1 = new 数码管(); S2 = new 数码管(); S3 = new 数码管(); S4 = new 数码管();
            F1 = new 数码管(); F2 = new 数码管(); F3 = new 数码管(); WF = new 底点管();
            数码管组 = new 数码管[] { S1, S2, S3, S4, F1, F2, F3 };
        }
        private void 构造子控件 ()
        {
            S1.Location = new Point(10, 10); S1.Name = "S1"; S1.Size = 常量.默认数码管大小;
            S2.Location = new Point(80, 10); S2.Name = "S2"; S2.Size = 常量.默认数码管大小;
            S3.Location = new Point(150, 10); S3.Name = "S3"; S3.Size = 常量.默认数码管大小;
            S4.Location = new Point(220, 10); S4.Name = "S4"; S4.Size = 常量.默认数码管大小;
            F1.Location = new Point(310, 10); F1.Name = "F1"; F1.Size = 常量.默认数码管大小;
            F2.Location = new Point(380, 10); F2.Name = "F2"; F2.Size = 常量.默认数码管大小;
            F3.Location = new Point(450, 10); F3.Name = "F3"; F3.Size = 常量.默认数码管大小;
            WF.Location = new Point(290, 10); WF.Name = "WF"; WF.Size = 常量.默认间隔管大小;
            Controls.Add(S1); Controls.Add(S2); Controls.Add(S3); Controls.Add(S4);
            Controls.Add(F1); Controls.Add(F2); Controls.Add(F3); Controls.Add(WF);
        }
        private void 构造父控件 ()
        {
            Margin = 无间距; Padding = 无间距; Name = "大秒管"; Size = 常量.默认大小;
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            ForeColor = 默认亮色; DarkColor = 默认暗色; BackColor = 默认背色;
            显示值 = 零时差; 快闪值 = false;
        }
        private void 构造 () { 定义子控件(); 构造子控件(); 构造父控件(); }
    }
}
