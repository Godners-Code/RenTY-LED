using static RTY.CM.ST;
using static RTY.点圈钟.PC元素.初始值;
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
using SDT = System.DateTime;

namespace RTY
{
    /// <summary>点圈钟</summary>
    public partial class 点圈钟 : FUC
    {
        private void InitForm ()
        {
            AutoScaleMode = 不缩放; Name = "点圈钟"; ResizeRedraw = true;
            ClientSize = 初始大小; ImeMode = 无输入法; Paint += (O, E) => ReDraw(O);
        }
        private void ReDraw (OBJ O) { G = CreateGraphics(); M.Resize(((FCT)O).Size); ReWidth(); V.Calc(); DrawPDCE(); }
        /// <summary>构造控件</summary>
        public 点圈钟 () { InitForm(); M.Resize(Size); InitPDCE(); ReWidth(); G = CreateGraphics(); }
        private GPH G; private readonly DPCE E = new DPCE();
        /// <summary>
        /// 点圈钟元素，[Key=Value.Name]：
        /// 0=背景, 1=细线, 2=粗线, 3=时针, 4=分针,
        /// 5=秒针, 6=中圈, 7=中点,  8=秒环, 9=秒扇
        /// </summary>
        [CMC("Appearance")]
        public DPCE 元素组 => E;
        private void InitPDCE ()
        { for (INT I = 0; I < 10; I++) { E.Add(I, new PCE(名[I], M.法[I], 色[I], 宽[I], 充[I], 启[I])); } }
        private void DrawPDCE () { for (INT I = 0; I < E.Count; I++) E[I].绘制(G, R, V); }
        private void ReWidth () { for (INT I = 0; I < 10; I++) E[I].宽度 = 宽[I] * R.W * M.SR * 线宽因子; }
        private readonly PCR R = new PCR(); private readonly PCV V = new PCV(); private readonly PCM M = new PCM();
        /// <summary>点圈钟比例</summary>
        [CMC("Appearance")]
        public PCR 比例 => R;
        /// <summary>点圈钟显示值</summary>
        [CMC("Appearance")]
        public PCV 显示值 => V;
        /// <summary>点圈钟绘图</summary>
        [CMC("Appearance")]
        public PCM 图案 => M;
        /// <summary>显示值，触发重绘</summary>
        public SDT Value { get => V.Value; set { V.Value = value; 重绘(); } }
        /// <summary>刷新显示</summary>
        public void 重绘 () => ReDraw(this);
    }
}
