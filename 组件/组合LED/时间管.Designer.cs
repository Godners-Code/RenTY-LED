using System;
using System.Drawing;
using static RTY.C静态;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    partial class 时间管
    {
        private 数码管 HH, HL, MH, ML, SH, SL; private 冒号管 CH, CL;
        private 数码管[] 数码管组; private 冒号管[] 冒号管组;
        private void 定义子控件 ()
        {
            HH = new 数码管(); HL = new 数码管(); MH = new 数码管(); ML = new 数码管();
            SH = new 数码管(); SL = new 数码管(); CH = new 冒号管(); CL = new 冒号管();
            数码管组 = new 数码管[] { HH, HL, MH, ML, SH, SL }; 冒号管组 = new 冒号管[] { CH, CL };
        }
        private void 构造子控件 ()
        {
            HH.Location = new Point(10, 10); HH.Name = "HH"; HH.Size = 常量.默认数码管大小;
            HL.Location = new Point(80, 10); HL.Name = "HL"; HL.Size = 常量.默认数码管大小;
            MH.Location = new Point(170, 10); MH.Name = "MH"; MH.Size = 常量.默认数码管大小;
            ML.Location = new Point(240, 10); ML.Name = "ML"; ML.Size = 常量.默认数码管大小;
            SH.Location = new Point(330, 10); SH.Name = "SH"; SH.Size = 常量.默认数码管大小;
            SL.Location = new Point(400, 10); SL.Name = "SL"; SL.Size = 常量.默认数码管大小;
            CH.Location = new Point(150, 10); CH.Name = "CH"; CH.Size = 常量.默认间隔管大小;
            CL.Location = new Point(310, 10); CL.Name = "CL"; CL.Size = 常量.默认间隔管大小;
            Controls.Add(SL); Controls.Add(SH); Controls.Add(CL); Controls.Add(ML);
            Controls.Add(MH); Controls.Add(CH); Controls.Add(HL); Controls.Add(HH);
        }
        private void 构造父控件 ()
        {
            Margin = 无间距; Padding = 无间距; Name = "时间管"; Size = 常量.默认大小;
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            ForeColor = 默认亮色; DarkColor = 默认暗色; BackColor = 默认背色;
            显示值 = 零时钟; 亮间隔 = false;
        }
        private void 构造 () { 定义子控件(); 构造子控件(); 构造父控件(); }
    }
}
