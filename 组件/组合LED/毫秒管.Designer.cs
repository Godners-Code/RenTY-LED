using System;
using System.Drawing;
using static RTY.C静态;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    partial class 毫秒管
    {
        private 数码管 FH, FM, FL; private 数码管[] 数码管组;
        private void 定义子控件 ()
        {
            FH = new 数码管(); FM = new 数码管(); FL = new 数码管();
            数码管组 = new 数码管[] { FH, FM, FL };
        }
        private void 构造子控件 ()
        {
            FL.Location = new Point(150, 10); FL.Name = "FL"; FL.Size = 常量.默认数码管大小;
            FM.Location = new Point(80, 10); FM.Name = "FM"; FM.Size = 常量.默认数码管大小;
            FH.Location = new Point(10, 10); FH.Name = "FH"; FH.Size = 常量.默认数码管大小;
            Controls.Add(FL); Controls.Add(FM); Controls.Add(FH);
        }
        private void 构造父控件 ()
        {
            Margin = 无间距; Padding = 无间距; Name = "毫秒管"; Size = 常量.默认大小;
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            ForeColor = 默认亮色; DarkColor = 默认暗色; BackColor = 默认背色;
            显示值 = 零时钟; 亮间隔 = true;
        }
        private void 构造 () { 定义子控件(); 构造子控件(); 构造父控件(); }
    }
}
