using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static RTY.CM.ZV;
using static RTY.CM.MT;
using GP = System.Drawing.Drawing2D.GraphicsPath;
using System.Drawing.Text;

namespace RTY
{
    /// <summary>点圈钟</summary>
    public partial class 点圈钟 : UserControl
    {
        /// <summary>构造控件</summary>
        public 点圈钟 ()
        {
            InitializeComponent(); 初始化元素组(); GPH = CreateGraphics();
        }
        /// <summary>点圈钟元素</summary>
        public readonly Dictionary<Int32, PC元素> 元素组 = new Dictionary<Int32, PC元素>();
        private void 初始化元素组 ()
        {
            Color 背景色 = Color.Black, 前景色 = Color.White, 强调色 = Color.Red; 元素组.Clear();
            元素组.Add(0, new PC元素("背景", 背景, 背景色, 1F, true, true));
            元素组.Add(6, new PC元素("中圈", 中圈, 前景色, 1F, true, true));
            元素组.Add(7, new PC元素("中点", 中点, 背景色, 1F, true, true));
            元素组.Add(2, new PC元素("粗线", 粗线, 前景色, 3F, false, true));
            元素组.Add(1, new PC元素("细线", 细线, 前景色, 1F, false, true));
            元素组.Add(3, new PC元素("时针", 时针, 前景色, 3F, false, true));
            元素组.Add(4, new PC元素("分针", 分针, 前景色, 2F, false, true));
            元素组.Add(5, new PC元素("秒针", 秒针, 强调色, 1F, false, true));
            元素组.Add(8, new PC元素("秒环", 秒环, 强调色, 1F, false, true));
            元素组.Add(9, new PC元素("秒扇", 秒扇, 强调色, 1F, true, true));
        }
        private Single 宽 => Size.Width; private Single 高 => Size.Height;
        private PointF 中心 => new PointF(宽 / 2F, 高 / 2F);
        /// <summary>点圈钟比例</summary>
        public PC比例 比例 = new PC比例(); private PC比例 R => 比例;        
        private static GP NGP { get { GP G = new GP(); G.Reset(); return G; } }
        private static void GP起线 (GP G) => G.StartFigure();
        private GP 背景 () { GP G = NGP; G.AddRectangle(new RectangleF(0F, 0F, 宽, 高)); return G; }
        private void GP中心 (GP G, Single 半径) => G.AddEllipse
            (中心.X - 宽 * 半径, 中心.Y - 高 * 半径, 宽 * 半径 * 2F, 高 * 半径 * 2F);
        private GP 中圈 () { GP G = NGP; GP中心(G, R.C); return G; }
        private GP 中点 () { GP G = NGP; GP中心(G, R.P); return G; }
        private void GP刻度 (GP G, Single 内径, Single 值, Single 满值)
            => G.AddLine(点(1F, 值, 满值), 点(内径, 值, 满值));
        private GP 粗线 ()
        { GP G = NGP; for (Int32 I = 0; I < 12; I++) { GP起线(G); GP刻度(G, R.B, I, 12); } return G; }
        private GP 细线 ()
        { GP G = NGP; for (Int32 I = 0; I < 60; I++) { GP起线(G); GP刻度(G, R.L, I, 60); } return G; }
        /// <summary>点圈钟显示值</summary>
        public PC显示值 显示值 = new PC显示值(); private PC显示值 V => 显示值;
        private PointF 时点 => 点(R.H, V.H, 12);
        private PointF 分点 => 点(R.M, V.M, 60);
        private PointF 秒点 => 点(R.S, V.S, 60);
        private Single 头角 => (Single)RadToDeg(AtanF(中心.Y - 秒点.Y, 中心.X - 秒点.X));
        private GP 时针 () { GP G = NGP; G.AddLine(中心, 时点); return G; }
        private GP 分针 () { GP G = NGP; G.AddLine(中心, 分点); return G; }
        private GP 秒针 () { GP G = NGP; G.AddLine(中心, 秒点); return G; }
        private void GP秒环 (GP G) =>
            G.AddEllipse(秒点.X - 宽 * R.F, 秒点.Y - 高 * R.F, 宽 * R.F * 2F, 高 * R.F * 2F);
        private GP 秒环 () { GP G = NGP; GP秒环(G); return G; }
        private void GP秒扇 (GP G) =>
            G.AddPie(秒点.X - 宽 * R.F, 秒点.Y - 高 * R.F, 宽 * R.F * 2F, 高 * R.F * 2F, 头角, V.F);
        private GP 秒扇 () { GP G = NGP; if (V.F == 0) return G; GP秒扇(G); return G; }
        private readonly Graphics GPH;



        /// <summary>刷新显示</summary>
        public void 重绘 () 
        { 

            for (Int32 I = 0; I < 元素组.Count; I++) 元素组[I].绘制(GPH); 
        }
        private const Single PI2 = (Single)Math.PI * 2F;
        private PointF 点 (Single 半径比例, Single 角度, Single 整圈)
        {
            Single 弧度 = 角度 / 整圈 * PI2;
            return new PointF(中心.X * (1F + 半径比例 * SinF(弧度)),
                中心.Y * (1F - 半径比例 * CosF(弧度)));
        }


    }
}
