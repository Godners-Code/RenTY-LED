using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static RTY.CM.ZV;
using static RTY.C静态;
using T字符集 = System.Collections.Generic.Dictionary<System.String, System.String>;

namespace RTY
{
    /// <summary>三位毫秒</summary>
    public partial class 毫秒管 : UserControl, I颜色, I时钟
    {
        private readonly C组合 常量 = new C组合(220, 130, 60, 110, 0, 0);
        private readonly C尺寸 尺寸; private readonly C颜色 颜色 = new C颜色();
        /// <summary>构造空间</summary>
        public 毫秒管 () { 构造(); 尺寸 = new C尺寸(this); }
        /// <summary>点亮颜色</summary>
        public override Color ForeColor { get => 颜色.亮色; set { 颜色.亮色 = value; 变色(); } }
        /// <summary>背景颜色</summary>
        public override Color BackColor { get => 颜色.背色; set { 颜色.背色 = value; 变色(); } }
        /// <summary>未亮颜色</summary>
        [Category("Appearance")]
        public Color DarkColor { get => 颜色.暗色; set { 颜色.暗色 = value; 变色(); } }
        private DateTime _显示值;
        /// <summary>显示值，只取毫秒</summary>
        [Category("Appearance")]
        public DateTime 显示值 { get => _显示值; set { _显示值 = value; 画数字(); } }
        /// <summary>保留属性，无用</summary>
        [Category("Appearance")]
        public Boolean 亮间隔 { get => true; set => 空方法(); }
        private void 变色 () => 常量.变色(this, 颜色);
        private void 画数字 ()
        { T字符集 T = 字符集(显示值); foreach (数码管 C in 数码管组) C.显示值 = T[C.Name]; }
        /// <summary>刷新显示</summary>
        public void 重绘 () => 画数字();
    }
}
