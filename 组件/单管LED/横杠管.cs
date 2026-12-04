using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static RTY.E形状;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    /// <summary>横杠管</summary>
    public partial class 横杠管 : UserControl, I单管, I颜色
    {
        private const String 真值表_键 = "空灭亮";
        private const String 真值表_值 = ",,左杠右";
        private readonly C单管 常量 = new C单管 (30F, 110F, 真值表_键, 真值表_值);
        private readonly C单元 杠 = new C单元("杠", 矩形, 1, 10, 5, 12),
            左 = new C单元("左", 椭圆, 0, 10, 2, 12), 右 = new C单元("右", 椭圆, 4, 10, 6, 12);
        private readonly C坐标 坐标; private readonly C单元[] 单元组; private readonly C刷子 刷子;
        /// <summary>构造控件</summary>
        public 横杠管 ()
        {
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            坐标 = new C坐标(this, 常量); Margin = 无间距; Padding = 无间距;
            单元组 = new C单元[] { 左, 杠, 右 }; 刷子 = new C刷子(常量); 显示值 = "空"; 重绘();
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
