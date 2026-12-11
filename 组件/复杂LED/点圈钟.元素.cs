using System;
using System.Drawing;
using GP = System.Drawing.Drawing2D.GraphicsPath;

namespace RTY
{
    partial class 点圈钟
    {
        /// <summary>点圈钟元素</summary>
        public class PC元素
        {
            /// <summary>是否显示</summary>
            public Boolean 显示;
            /// <summary>元素名称</summary>
            public readonly String 名称;
            internal Pen 画笔;
            internal Brush 刷子;
            private Color _颜色;
            /// <summary>元素颜色</summary>
            public Color 颜色
            { get => _颜色; set { _颜色 = value; 画笔 = new Pen(_颜色, 宽度); 刷子 = new SolidBrush(_颜色); } }
            private Single _宽度;
            /// <summary>元素宽度</summary>
            public Single 宽度 { get => _宽度; set { _宽度 = value; 画笔 = new Pen(_颜色, 宽度); } }
            internal readonly Func<GP> 画法;
            internal readonly Boolean 填充;
            internal void 绘制 (Graphics G)
            { if (!显示) return; if (填充) G.FillPath(刷子, 画法()); else G.DrawPath(画笔, 画法()); }
            internal PC元素 (String 名称, Func<GP> 画法, Color 颜色, Single 宽度,
                Boolean 填充, Boolean 显示)
            {
                this.名称 = 名称; this.画法 = 画法; this.填充 = 填充; this.显示 = 显示;
                _颜色 = 颜色; _宽度 = 宽度; 画笔 = new Pen(颜色, 宽度); 刷子 = new SolidBrush(颜色);
            }
            /// <summary>返回表示当前对象的字符串</summary><returns>表示当前对象的字符串</returns>
            public override string ToString () =>
                $"名称=[{名称}], 类型=[{(填充 ? "填充" : "线条")}], 显示=[{显示}], " +
                $"颜色=[{颜色.R}, {颜色.G}, {颜色.B}]{(填充 ? String.Empty : $", 宽度=[{宽度}]")}";
        }
    }
}
