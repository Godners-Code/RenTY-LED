using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static RTY.C静态;
using T字符集 = System.Collections.Generic.Dictionary<System.String, System.String>;

namespace RTY
{
    /// <summary>六位时间，两个冒号</summary>
    public partial class 时间管 : UserControl, I颜色, I时钟
    {
        private readonly C组合 常量 = new C组合(470, 130, 60, 110, 10, 110);
        private readonly C尺寸 尺寸; private readonly C颜色 颜色 = new C颜色();
        /// <summary>构造控件</summary>
        public 时间管 () { 构造(); 尺寸 = new C尺寸(this); }
        /// <summary>点亮颜色</summary>
        public override Color ForeColor { get => 颜色.亮色; set { 颜色.亮色 = value; 变色(); } }
        /// <summary>背景颜色</summary>
        public override Color BackColor { get => 颜色.背色; set { 颜色.背色 = value; 变色(); } }
        /// <summary>未亮颜色</summary>
        [Category("Appearance")]
        public Color DarkColor { get => 颜色.暗色; set { 颜色.暗色 = value; 变色(); } }
        private DateTime _显示值;
        /// <summary>显示值（只取时间）</summary>
        [Category("Appearance")]
        public DateTime 显示值 { get => _显示值; set { _显示值 = value; 画数字(); } }
        private Boolean _亮间隔; private String 间隔字 => 亮间隔 ? "亮" : "灭";
        /// <summary>冒号点亮</summary>
        [Category("Appearance")]
        public Boolean 亮间隔 { get => _亮间隔; set { _亮间隔 = value; 画间隔(); } }
        private void 变色 () => 常量.变色(this, 颜色);
        private void 画间隔 () { CH.显示值 = 间隔字; CL.显示值 = 间隔字; }
        private void 画数字 ()
        { T字符集 T = 字符集(显示值); foreach (数码管 C in 数码管组) C.显示值 = T[C.Name]; }
        /// <summary>刷新显示</summary>
        public void 重绘 () { 画数字(); 画间隔(); }
    }
}
