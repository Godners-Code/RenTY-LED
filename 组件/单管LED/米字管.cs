using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static RTY.E形状;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    /// <summary>十六段字符</summary>
    public partial class 米字管 : UserControl, I单管, I颜色
    {
        private const String 真值表_键 = "空*.,/\\-|<>{}'\"+=0123456789" +
                "AaBbCcDdEeFfGgHhIiJjKkLlMmNnOoPpQqRrSsTtUuVvWwXxYyZz";
        private const String 真值表_值 = ",子丑寅卯辰巳午未,己,己午,卯未,丑巳,子辰,寅午,卯巳,丑未," +
                "乙戊子寅午,甲己寅辰午,寅,辛寅,子寅辰午,甲子,甲乙丙丁戊己庚辛卯未,丙丁卯,甲乙丙戊己庚子辰," +
                "甲乙丙丁戊己子辰,丙丁辛子辰,甲乙丁戊己辛子辰,甲乙丁戊己庚辛子辰,甲乙丙丁," +
                "甲乙丙丁戊己庚辛子辰,甲乙丙丁戊己辛子辰,甲乙丙丁庚辛子辰,甲乙丙丁戊己庚子辰," +
                "甲乙丙丁戊己寅辰午,丁戊己庚辛子辰,甲乙戊己庚辛,戊己庚子辰,甲乙丙丁戊己寅午,丙丁戊己庚子辰," +
                "甲乙戊己庚辛子辰,甲乙丙戊己庚辛子辰,甲乙庚辛子辰,乙子寅辰午,甲乙丁戊己庚辛辰," +
                "甲乙丙丁戊己丑辰,丙丁庚辛子辰,丁庚辛子辰,甲乙戊己寅午,甲乙午,甲乙己庚寅午,己庚寅午," +
                "庚辛子卯巳,寅卯巳午,戊己庚辛,戊寅午,丙丁庚辛丑卯午,丁庚子辰午,丙丁庚辛丑巳,丁庚子辰," +
                "甲乙丙丁戊己庚辛,丁戊己庚子辰,甲乙丙庚辛子辰,甲庚辛子寅,甲乙丙丁戊己庚辛巳,甲辛子寅午," +
                "甲乙丙庚辛子辰巳,庚子,甲乙戊己丑巳,戊辰巳,甲乙寅午,戊子寅辰午,丙丁戊己庚辛,丁戊己庚,庚辛卯未," +
                "庚未,丙丁庚辛寅巳未,丁庚巳未,丑卯巳未,子辰巳未,丙辛子辰午,丙丁戊寅辰,甲乙戊己卯未,己子未";
        // 参考： https://www.opledtw.com/zh-hant/blog/7-segment-16-segment-display-numeral-alphabet-explained/
        private readonly C单管 常量 = new C单管(100F, 150F, 真值表_键, 真值表_值);
        private readonly C单元 甲 = new C单元("甲", 多边形, 2, 1, 3, 0, 9, 0, 9, 2, 3, 2),
            乙 = new C单元("乙", 多边形, 11, 0, 17, 0, 18, 1, 17, 2, 11, 2),
            丙 = new C单元("丙", 多边形, 19, 2, 20, 3, 20, 13, 19, 14, 18, 13, 18, 3),
            丁 = new C单元("丁", 多边形, 19, 16, 20, 17, 20, 27, 19, 28, 18, 27, 18, 17),
            戊 = new C单元("戊", 多边形, 11, 28, 17, 28, 18, 29, 17, 30, 11, 30),
            己 = new C单元("己", 多边形, 2, 29, 3, 28, 9, 28, 9, 30, 3, 30),
            庚 = new C单元("庚", 多边形, 1, 16, 2, 17, 2, 27, 1, 28, 0, 27, 0, 17),
            辛 = new C单元("辛", 多边形, 1, 2, 2, 3, 2, 13, 1, 14, 0, 13, 0, 3),
            子 = new C单元("子", 多边形, 2, 15, 3, 14, 9, 14, 9, 16, 3, 16),
            丑 = new C单元("丑", 多边形, 3, 3, 8, 11, 8, 13, 3, 5),
            寅 = new C单元("寅", 多边形, 10, 2, 11, 3, 11, 13, 10, 14, 9, 13, 9, 3),
            卯 = new C单元("卯", 多边形, 17, 3, 17, 5, 12, 13, 12, 11),
            辰 = new C单元("辰", 多边形, 11, 14, 17, 14, 18, 15, 17, 16, 11, 16),
            巳 = new C单元("巳", 多边形, 12, 17, 17, 25, 17, 27, 12, 19),
            午 = new C单元("午", 多边形, 10, 16, 11, 17, 11, 27, 10, 28, 9, 27, 9, 17),
            未 = new C单元("未", 多边形, 8, 17, 8, 19, 3, 27, 3, 25);
        private readonly C坐标 坐标; private readonly C单元[] 单元组; private readonly C刷子 刷子;
        /// <summary>构造控件</summary>
        public 米字管 ()
        {
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            坐标 = new C坐标(this, 常量); Margin = 无间距; Padding = 无间距;
            单元组 = new C单元[] { 甲, 乙, 丙, 丁, 戊, 己, 庚, 辛, 子, 丑, 寅, 卯, 辰, 巳, 午, 未 };
            刷子 = new C刷子(常量); 显示值 = "空"; 重绘();
        }
        /// <summary>点亮颜色</summary>
        public override Color ForeColor { get => 刷子.亮色; set { 刷子.亮色 = value; 重绘(); } }
        /// <summary>背景颜色</summary>
        public override Color BackColor { get => 刷子.背色; set { 刷子.背色 = value; 重绘(); } }
        /// <summary>未亮颜色</summary>
        [Category("Appearance")]
        public Color DarkColor { get => 刷子.暗色; set { 刷子.暗色 = value; 重绘(); } }
        private String _显示值 = "空";
        /// <summary>显示值</summary>
        [Category("Appearance")]
        public String 显示值 { get => _显示值; set { _显示值 = 常量.溢出字(value); 重绘(); } }
        private void 重算 () => 坐标.更新(单元组);
        private Brush 选色 (String 区位) => 刷子.获取(显示值, 区位);
        /// <summary>刷新显示</summary>
        public void 重绘 ()
        {
            重算(); Graphics G = CreateGraphics(); G.Clear(刷子.背色);
            foreach (C单元 元 in 单元组) G.FillRegion(选色(元.字符), 元.区域); G.Dispose();
        }
    }
}
