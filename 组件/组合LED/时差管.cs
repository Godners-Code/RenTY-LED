using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using T字符集 = System.Collections.Generic.Dictionary<System.String, System.String>;
using static RTY.C静态;

namespace RTY
{
    /// <summary>六位时差，分、秒、百分秒</summary>
    public partial class 时差管 : UserControl, I颜色, I时差
    {
        private readonly C组合 常量 = new C组合(470, 130, 60, 110, 30, 110);
        private readonly C尺寸 尺寸; private readonly C颜色 颜色 = new C颜色();
        /// <summary>构造控件</summary>
        public 时差管 () { 构造(); 尺寸 = new C尺寸(this); }
        /// <summary>点亮颜色</summary>
        public override Color ForeColor { get => 颜色.亮色; set { 颜色.亮色 = value; 变色(); } }
        /// <summary>背景颜色</summary>
        public override Color BackColor { get => 颜色.背色; set { 颜色.背色 = value; 变色(); } }
        /// <summary>未亮颜色</summary>
        [Category("Appearance")]
        public Color DarkColor { get => 颜色.暗色; set { 颜色.暗色 = value; 变色(); } }
        private TimeSpan _显示值;
        /// <summary>显示值（只取日期）</summary>
        [Category("Appearance")]
        public TimeSpan 显示值 { get => _显示值; set { _显示值 = 非负时差(value); 画数字(); } }
        private Boolean _快闪点, _慢闪点;
        private String 快闪字 => 快闪点 ? "亮" : "灭";
        private String 慢闪字 => 慢闪点 ? "亮" : "灭";
        /// <summary>快速闪烁</summary>
        [Category("Appearance")]
        public Boolean 快闪点 { get => _快闪点; set { _快闪点 = value; 画间隔(); } }
        /// <summary>慢速闪烁</summary>
        [Category("Appearance")]
        public Boolean 慢闪点 { get => _慢闪点; set { _慢闪点 = value; 画间隔(); } }
        private void 变色 () => 常量.变色(this, 颜色);
        private void 画间隔 () { WS.显示值 = 慢闪字; WF.显示值 = 快闪字; }
        private void 画数字 ()
        { T字符集 T = C静态.字符集(显示值); foreach (数码管 C in 数码管组) C.显示值 = T[C.Name]; }
        /// <summary>刷新显示</summary>
        public void 重绘 () { 画数字(); 画间隔(); }
    }
}
