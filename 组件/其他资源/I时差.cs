using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTY
{
    /// <summary>时差组合管</summary>
    public interface I时差
    {
        /// <summary>控件名称</summary>
        /// <remarks>引用父类</remarks>
        String Name { get; set; }
        /// <summary>显示时钟</summary>
        TimeSpan 显示值 { get; set; }
        /// <summary>慢闪点</summary>
        Boolean 慢闪点 { get; set; }
        /// <summary>快闪点</summary>
        Boolean 快闪点 { get; set; }
        /// <summary>刷新显示</summary>
        void 重绘 ();
    }
}
