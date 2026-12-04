using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static RTY.E形状;
using T点组 = System.Collections.Generic.List<System.Drawing.PointF>;
using T画法 = System.Collections.Generic.Dictionary<RTY.E形状, System.Func<System.Int32[], System.Drawing.Region>>;


namespace RTY
{
    internal class C坐标
    {
        private readonly Control C; private readonly C单管 S;
        private Single  CW, CH, DW, DH; // 控件宽度, 控件高度, 默认宽度, 默认高度
        private readonly T画法 画法 = new T画法();
        private void 定义画法 () { 画法.Add(多边形, 做多边形); 画法.Add(矩形, 做矩形); 画法.Add(椭圆, 做椭圆); }
        private PointF 新点 (Single X, Single Y) => new PointF(X * 5F * CW / DW, Y * 5F * CH / DH);
        private SizeF 大小 (PointF 左上, PointF 右下) => new SizeF(右下.X - 左上.X, 右下.Y - 左上.Y);
        private Region 做多边形 (Int32[] 坐标组) // 点1[X], 点1[Y], 点2[X], 点2[Y], ……
        {
            GraphicsPath GP = new GraphicsPath(); T点组 点组 = new T点组();
            for (Int32 I = 0; I < 坐标组.Length;) 点组.Add(新点(坐标组[I++], 坐标组[I++]));
            GP.AddPolygon(点组.ToArray()); return new Region(GP);
        }
        private Region 做矩形 (Int32[] 坐标组) =>   // 左上[X], 左上[Y], 右下[X], 右下[Y]
            做多边形(new Int32[] { 坐标组[0], 坐标组[1], 坐标组[2],
                坐标组[1], 坐标组[2], 坐标组[3], 坐标组[0], 坐标组[3] });
        private Region 做椭圆 (Int32[] 坐标组)   // 左上[X], 左上[Y], 右下[X], 右下[Y]
        {
            GraphicsPath GP = new GraphicsPath();
            PointF 左上 = 新点(坐标组[0], 坐标组[1]), 右下 = 新点(坐标组[2], 坐标组[3]);
            GP.AddEllipse(new RectangleF(左上, 大小(左上, 右下))); return new Region(GP);
        }
        private void 初始化 () { CW = C.Width; CH = C.Height; DW = S.默认宽度; DH = S.默认高度; }
        private void 更新单元组 (C单元[] US) { foreach (C单元 U in US) U.区域 = 画法[U.形状](U.基准); }
        internal void 更新 (C单元[] US) { 初始化(); 更新单元组(US); }
        internal C坐标 (Control 控件, C单管 常量) { 定义画法(); C = 控件; S = 常量; 初始化(); }
    }
}
