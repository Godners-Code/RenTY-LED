using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using T色集 = System.Collections.Generic.Dictionary<System.Int32, System.Drawing.Color>;
using static RTY.C静态;

namespace RTY
{
    internal class C颜色
    {
        internal Color 亮色 { get; set; }
        internal Color 暗色 { get; set; }
        internal Color 背色 { get; set; }
        internal C颜色 () { 亮色 = 默认亮色; 暗色 = 默认暗色; 背色 = 默认背色; }

    }
}
