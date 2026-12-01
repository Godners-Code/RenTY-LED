using System.Drawing;
using System.Windows.Forms;
using static RTY.C静态;

namespace RTY
{
    partial class 时差管
    {
        private 数码管 MH, ML, SH, SL, FH, FL; private 冒号管 WS; private 底点管 WF;
        private 数码管[] 数码管组;
        private void 定义子控件 ()
        {
            MH = new 数码管(); ML = new 数码管(); SH = new 数码管(); SL = new 数码管();
            FH = new 数码管(); FL = new 数码管(); WS = new 冒号管(); WF = new 底点管();
            数码管组 = new 数码管[] { MH, ML, SH, SL, FH, FL };
        }
        private void 构造子控件 ()
        {
            MH.Location = new Point(10, 10); MH.Name = "MH"; MH.Size = 常量.默认数码管大小;
            ML.Location = new Point(80, 10); ML.Name = "ML"; ML.Size = 常量.默认数码管大小;
            WS.Location = new Point(150, 10); WS.Name = "WS"; WS.Size = 常量.默认间隔管大小;
            SH.Location = new Point(170, 10); SH.Name = "SH"; SH.Size = 常量.默认数码管大小;
            SL.Location = new Point(240, 10); SL.Name = "SL"; SL.Size = 常量.默认数码管大小;
            WF.Location = new Point(310, 10); WF.Name = "WF"; WF.Size = 常量.默认间隔管大小;
            FH.Location = new Point(330, 10); FH.Name = "FH"; FH.Size = 常量.默认数码管大小;
            FL.Location = new Point(400, 10); FL.Name = "FL"; FL.Size = 常量.默认数码管大小;
            Controls.Add(FL); Controls.Add(FH); Controls.Add(WF); Controls.Add(SL);
            Controls.Add(SH); Controls.Add(WS); Controls.Add(ML); Controls.Add(MH);
        }
        private void 构造父控件 ()
        {
            Margin = 无间距; Padding = 无间距; Name = "时差管"; Size = 常量.默认大小;
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            ForeColor = 默认亮色; DarkColor = 默认暗色; BackColor = 默认背色;
            显示值 = 零时差; 快闪值 = false; 慢闪值 = false;
        }
        private void 构造 () { 定义子控件(); 构造子控件(); 构造父控件(); }
    }
}
