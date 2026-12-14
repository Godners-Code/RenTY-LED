using BOL = System.Boolean;
using BRS = System.Drawing.Brush;
using FCN = System.Func<RTY.点圈钟.PC比例, RTY.点圈钟.PC显示值, System.Drawing.Drawing2D.GraphicsPath>;
using GPH = System.Drawing.Graphics;
using PCR = RTY.点圈钟.PC比例;
using PCV = RTY.点圈钟.PC显示值;
using PEN = System.Drawing.Pen;
using SBR = System.Drawing.SolidBrush;
using SDC = System.Drawing.Color;
using SGL = System.Single;
using STR = System.String;

namespace RTY
{
    partial class 点圈钟
    {
        /// <summary>点圈钟元素</summary>
        public class PC元素
        {
            /// <summary>是否显示</summary>
            public BOL 显示 { get; set; }
            /// <summary>元素名称</summary>
            public STR 名称 { get; }
            /// <summary>画笔</summary>
            public PEN 画笔 { get; private set; }
            /// <summary>刷子</summary>
            public BRS 刷子 { get; private set; }
            private SDC _颜色;
            /// <summary>元素颜色</summary>
            public SDC 颜色
            { get => _颜色; set { _颜色 = value; 画笔 = new PEN(_颜色, 宽度); 刷子 = new SBR(_颜色); } }
            private SGL _宽度;
            /// <summary>元素宽度</summary>
            public SGL 宽度 { get => _宽度; set { _宽度 = value; 画笔 = new PEN(_颜色, 宽度); } }
            private readonly FCN 画法;
            private readonly BOL 填充;
            internal void 绘制 (GPH G, PCR R, PCV V)
            { if (!显示) return; if (填充) G.FillPath(刷子, 画法(R, V)); else G.DrawPath(画笔, 画法(R, V)); }
            internal PC元素 (STR 名称, FCN 画法, SDC 颜色, SGL 宽度, BOL 填充, BOL 显示)
            {
                this.名称 = 名称; this.画法 = 画法; this.填充 = 填充; this.显示 = 显示;
                _颜色 = 颜色; _宽度 = 宽度; 画笔 = new PEN(颜色, 宽度); 刷子 = new SBR(颜色);
            }
            /// <summary>返回表示当前对象的字符串</summary><returns>表示当前对象的字符串</returns>
            public override string ToString () =>
                $"名称=[{名称}], 类型=[{(填充 ? "填充" : "线条")}], 显示=[{显示}], " +
                $"颜色=[{颜色.R}, {颜色.G}, {颜色.B}]{(填充 ? STR.Empty : $", 宽度=[{宽度}]")}";
        }
    }
}
