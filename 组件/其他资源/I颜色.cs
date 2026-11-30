using System;
using System.Drawing;

namespace RTY
{
    /// <summary>三种颜色</summary>
    public interface I颜色
    {
        /// <summary>控件名称</summary>
        /// <remarks>引用父类</remarks>
        String Name { get; set; }
        /// <summary>点亮颜色</summary>
        Color ForeColor { get; set; }
        /// <summary>未亮颜色</summary>
        Color DarkColor { get; set; }
        /// <summary>背景颜色</summary>
        Color BackColor { get; set; }
    }
}
