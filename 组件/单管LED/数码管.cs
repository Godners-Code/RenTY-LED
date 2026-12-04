using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static RTY.E形状;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    /// <summary>七段数字</summary>
    public partial class 数码管 : UserControl, I单管, I颜色
    {
        private const String 真值表_键 = "空0123456789_ABCDEFabcdef";
        private const String 真值表_值 = ",上下乾坤艮巽,艮巽,上中下坤艮,上中下艮巽,中乾艮巽," +
            "上中下乾巽,上中下乾坤巽,上艮巽,上中下乾坤艮巽,上中下乾艮巽,下,上中乾坤艮巽," +
            "中下乾坤巽, 上下乾坤,中下坤艮巽,上中下乾坤,上中乾坤,上中乾坤艮巽,中下乾坤巽," +
            "上下乾坤,中下坤艮巽,上中下乾坤,上中乾坤";
        private readonly C单管 常量 = new C单管(60F, 110F, 真值表_键, 真值表_值);
        private readonly C单元 上 = new C单元("上", 多边形, 2, 1, 3, 0, 9, 0, 10, 1, 9, 2, 3, 2),
            中 = new C单元("中", 多边形, 2, 11, 3, 10, 9, 10, 10, 11, 9, 12, 3, 12),
            下 = new C单元("下", 多边形, 2, 21, 3, 20, 9, 20, 10, 21, 9, 22, 3, 22),
            乾 = new C单元("乾", 多边形, 1, 2, 2, 3, 2, 9, 1, 10, 0, 9, 0, 3),
            坤 = new C单元("坤", 多边形, 1, 12, 2, 13, 2, 19, 1, 20, 0, 19, 0, 13),
            艮 = new C单元("艮", 多边形, 11, 2, 12, 3, 12, 9, 11, 10, 10, 9, 10, 3),
            巽 = new C单元("巽", 多边形, 11, 12, 12, 13, 12, 19, 11, 20, 10, 19, 10, 12);
        private readonly C坐标 坐标; private readonly C单元[] 单元组; private readonly C刷子 刷子;
        /// <summary>构造控件</summary>
        public 数码管 ()
        {
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            坐标 = new C坐标(this, 常量); Margin = 无间距; Padding = 无间距; 刷子 = new C刷子(常量);
            单元组 = new C单元[] { 上, 中, 下, 乾, 坤, 艮, 巽 }; 显示值 = "空"; 重绘();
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
