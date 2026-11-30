using System;
using System.Drawing;

namespace RTY
{
    internal class C单元
    {
        internal Region 区域; internal readonly String 字符;
        internal readonly Int32[] 基准; internal readonly E形状 形状;
        public override String ToString () => 字符;
        internal C单元 (String 位置, E形状 形状, Int32[] 基准)
        { this.字符 = 位置; this.基准 = 基准; this.形状 = 形状; 区域 = new Region(); }
        internal C单元 (String 位置, E形状 形状, Int32 X1, Int32 Y1, Int32 X2, Int32 Y2)
        {
            字符 = 位置; this.形状 = 形状; 区域 = new Region();
            基准 = new Int32[] { X1, Y1, X2, Y2 };
        }
        internal C单元 (String 位置, E形状 形状, Int32 X1, Int32 Y1, Int32 X2, Int32 Y2,
            Int32 X3, Int32 Y3, Int32 X4, Int32 Y4)
        {
            字符 = 位置; this.形状 = 形状; 区域 = new Region();
            基准 = new Int32[] { X1, Y1, X2, Y2, X3, Y3, X4, Y4 };
        }
        internal C单元 (String 位置, E形状 形状, Int32 X1, Int32 Y1, Int32 X2, Int32 Y2,
            Int32 X3, Int32 Y3, Int32 X4, Int32 Y4, Int32 X5, Int32 Y5)
        {
            字符 = 位置; this.形状 = 形状; 区域 = new Region();
            基准 = new Int32[] { X1, Y1, X2, Y2, X3, Y3, X4, Y4, X5, Y5 };
        }
        internal C单元 (String 位置, E形状 形状, Int32 X1, Int32 Y1, Int32 X2, Int32 Y2,
            Int32 X3, Int32 Y3, Int32 X4, Int32 Y4, Int32 X5, Int32 Y5, Int32 X6, Int32 Y6)
        {
            字符 = 位置; this.形状 = 形状; 区域 = new Region();
            基准 = new Int32[] { X1, Y1, X2, Y2, X3, Y3, X4, Y4, X5, Y5, X6, Y6 };
        }
    }
}
