using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static RTY.E形状;
using static RTY.CM.ZV;
using static RTY.CM.ST;

namespace RTY
{
    /// <summary>冒号</summary>
    public partial class 冒号管 : UserControl, I单管, I颜色
    {
        private const String 真值表_键 = "空灭亮";
        private const String 真值表_值 = ",,上下";
        private readonly C单管 常量 = new C单管(10F, 110F, 真值表_键, 真值表_值);
        private readonly C单元 上 = new C单元("上", 矩形, 0, 6, 2, 8),
            下 = new C单元("下", 矩形, 0, 14, 2, 16);
        private readonly C坐标 坐标; private readonly C单元[] 单元组; private readonly C刷子 刷子;
        /// <summary>构造控件</summary>
        public 冒号管 ()
        {
            AutoScaleMode = 不缩放; ClientSize = 常量.默认大小; ImeMode = 无输入法;
            坐标 = new C坐标(this, 常量); Margin = 无间距; Padding = 无间距;
            单元组 = new C单元[] { 上, 下 }; 刷子 = new C刷子(常量); 显示值 = "空"; 重绘();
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
