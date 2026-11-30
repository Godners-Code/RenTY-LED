using System;

namespace RTY
{
    /// <summary>单管LED</summary>
    public interface I单管
    {
        /// <summary>控件名称</summary>
        /// <remarks>引用父类</remarks>
        String Name { get; set; }
        /// <summary>显示字符</summary>
        String 显示值 { get; set; }
        /// <summary>刷新显示</summary>
        void 重绘 ();
    }
}
