using System.Drawing;
using CLR = System.Drawing.Color;
using CMC = System.ComponentModel.CategoryAttribute;
using DPCE = System.Collections.Generic.Dictionary<System.Int32, RTY.点圈钟.PC元素>;
using FCT = System.Windows.Forms.Control;
using FUC = System.Windows.Forms.UserControl;
using GPH = System.Drawing.Graphics;
using INT = System.Int32;
using OBJ = System.Object;
using PCE = RTY.点圈钟.PC元素;
using PCM = RTY.点圈钟.PC图案;
using PCR = RTY.点圈钟.PC比例;
using PCV = RTY.点圈钟.PC显示值;
using PEA = System.Windows.Forms.PaintEventArgs;
using SAA = System.EventArgs;
using SZF = System.Drawing.SizeF;



namespace RTY
{
    /// <summary>点圈钟</summary>
    public partial class 点圈钟 : FUC
    {
        /// <summary>构造控件</summary>
        public 点圈钟 () { InitializeComponent(); M.Resize(Size); InitPDCE(); G = CreateGraphics(); }
        private readonly GPH G;
        private readonly DPCE E = new DPCE();
        /// <summary>点圈钟元素</summary>
        /// <remarks>Key, Value.Name: 0 = 背景, 1 = 细线, 2 = 粗线, 3 = 时针, 4 = 分针, 5 = 秒针, 6 = 中圈, 7 = 中点,  8 = 秒环, 9 = 秒扇</remarks>
        [CMC("Appearance")]
        public DPCE 元素组 => E;
        private void InitPDCE ()
        {
            CLR 背景色 = CLR.Black, 前景色 = CLR.White, 强调色 = CLR.Red; E.Clear();
            E.Add(0, new PCE("背景", M.G0, 背景色, 1F, true, true));
            E.Add(6, new PCE("中圈", M.G6, 前景色, 1F, true, true));
            E.Add(7, new PCE("中点", M.G7, 背景色, 1F, true, true));
            E.Add(2, new PCE("粗线", M.G2, 前景色, 3F, false, true));
            E.Add(1, new PCE("细线", M.G1, 前景色, 1F, false, true));
            E.Add(3, new PCE("时针", M.G3, 前景色, 3F, false, true));
            E.Add(4, new PCE("分针", M.G4, 前景色, 2F, false, true));
            E.Add(5, new PCE("秒针", M.G5, 强调色, 1F, false, true));
            E.Add(8, new PCE("秒环", M.G8, 强调色, 1F, false, true));
            E.Add(9, new PCE("秒扇", M.G9, 强调色, 1F, true, true));
        }
        private void DrawPDCE () { for (INT I = 0; I < E.Count; I++) E[I].绘制(G, R, V); }
        private PCR R = new PCR(); private PCV V = new PCV(); private PCM M = new PCM();
        /// <summary>点圈钟比例</summary>
        [CMC("Appearance")]
        public PCR 比例 => R;
        /// <summary>点圈钟显示值</summary>
        [CMC("Appearance")]
        public PCV 显示值 => V;
        /// <summary>点圈钟绘图</summary>
        [CMC("Appearance")]
        public PCM 图案 => M;
        /// <summary>刷新显示</summary>
        public void 重绘 () => 大小(Size);
        /// <summary>设置大小</summary>
        public void 大小 (SZF S) { M.Resize(S); V.Calc(); DrawPDCE(); }

        private SZF OS(OBJ O) => ((FCT)O).Size;
        private void RS_PEA (OBJ O, PEA E) => 大小(OS(O));
        private void RS_EA (OBJ O, SAA E) => 大小(OS(O));
    }
}

