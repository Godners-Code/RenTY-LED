using System;
using System.Drawing;
using static RTY.C静态;

namespace RTY
{
    internal class C刷子
    {
        private readonly C单管 S; private Brush 亮刷, 暗刷;
        internal Color 背色 { get; set; }
        internal Color 亮色 { get => ((SolidBrush)亮刷).Color; set => 亮刷 = new SolidBrush(value); }
        internal Color 暗色 { get => ((SolidBrush)暗刷).Color; set => 暗刷 = new SolidBrush(value); }
        internal Brush 获取 (String 显示值, String 区位) => S.真值表[显示值].Contains(区位) ? 亮刷 : 暗刷;
        internal C刷子 (C单管 常量)
        { S = 常量; 亮刷 = new SolidBrush(默认亮色); 暗刷 = new SolidBrush(默认暗色); 背色 = 默认背色; }
    }
}
