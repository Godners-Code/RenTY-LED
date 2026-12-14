using static RTY.CM.MT;
using static System.Math;
using FCN = System.Func<RTY.点圈钟.PC比例, RTY.点圈钟.PC显示值, System.Drawing.Drawing2D.GraphicsPath>;
using GP = System.Drawing.Drawing2D.GraphicsPath;
using PCR = RTY.点圈钟.PC比例;
using PCV = RTY.点圈钟.PC显示值;
using PTF = System.Drawing.PointF;
using RTF = System.Drawing.RectangleF;
using SGL = System.Single;
using STR = System.String;
using SZF = System.Drawing.SizeF;
using SZR = System.Drawing.Size;

namespace RTY
{
    partial class 点圈钟
    {
        private static readonly SZR 初始大小 = new SZR(256,256);
        private const SGL 线宽因子 = 0.0078125F;
        /// <summary>点圈钟图案</summary>
        public class PC图案
        {
            private const SGL PI2 = (SGL)PI * 2F;
            private SGL W, H; PTF C; private GP G; private SGL I; private PTF PS; internal SGL SR;
            private static GP NG { get { GP G = new GP(); G.Reset(); return G; } }
            private PTF CP (SGL R, SGL D) // 点（半径比例，角度，整圈角度=60）
            { SGL A = D / 60F * PI2; return new PTF(C.X * (1F + R * SinF(A)), C.Y * (1F - R * CosF(A))); }
            private void GS (GP G) => G.StartFigure();
            private void PE (GP G, SGL R, SGL V) => G.AddLine(CP(1F, V), CP(R, V)); // GP刻度（内径，值，整圈角度=60）
            private void PC (GP G, SGL R, SGL V) => G.AddLine(C, CP(R, V)); // GP指针（外径，值，整圈角度=60）
            private void PR (GP G, SGL R) => G.AddEllipse(C.X - W * R, C.Y - H * R, W * R * 2F, H * R * 2F); // GP中心（半径）
            internal GP G0 (PCR R, PCV V) { G = NG; G.AddRectangle(new RTF(0F, 0F, W, H)); return G; } // 背景
            internal GP G1 (PCR R, PCV V) { G = NG; for (I = 0; I < 60; I++) { GS(G); PE(G, R.L, I); } return G; } // 细线
            internal GP G2 (PCR R, PCV V) { G = NG; for (I = 0; I < 60; I += 5) { GS(G); PE(G, R.B, I); } return G; } // 粗线
            internal GP G3 (PCR R, PCV V) { G = NG; PC(G, R.H, V.H * 5F); return G; } // 时针
            internal GP G4 (PCR R, PCV V) { G = NG; PC(G, R.M, V.M); return G; } // 分针
            internal GP G5 (PCR R, PCV V) { G = NG; PS = CP(R.S, V.S); G.AddLine(C, PS); return G; } // 秒针            
            internal GP G6 (PCR R, PCV V) { G = NG; PR(G, R.C); return G; } // 中圈
            internal GP G7 (PCR R, PCV V) { G = NG; PR(G, R.P); return G; } // 中点
            internal GP G8 (PCR R, PCV V) // 秒环
            { G = NG; G.AddEllipse(PS.X - W * R.F, PS.Y - H * R.F, W * R.F * 2F, H * R.F * 2); return G; }
            internal GP G9 (PCR R, PCV V) // 秒扇
            {
                SGL PA = (SGL)RadToDeg(AtanF(C.Y - PS.Y, C.X - PS.X)); G = NG;
                G.AddPie(PS.X - W * R.F, PS.Y - H * R.F, W * R.F * 2F, H * R.F * 2F, PA, V.F); return G;
            }
            internal void Resize (SZF S) { W = S.Width; H = S.Height; C = new PTF(W / 2F, H / 2F); SR = SqrtF(W * H); }
            internal readonly FCN[] 法;  // 绘制方法（为构件控件提供数组）
            internal PC图案 () { 法 = new FCN[] { G0, G1, G2, G3, G4, G5, G6, G7, G8, G9 }; }
            /// <summary>返回表示当前对象的字符串</summary><returns>表示当前对象的字符串</returns>
            public override STR ToString () => $"宽={W}, 高={H}, 中心=[{C.X}, {C.Y}]";
        }
    }
}
