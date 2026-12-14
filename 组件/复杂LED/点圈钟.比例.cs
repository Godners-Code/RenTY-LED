using SGL = System.Single;

namespace RTY
{
    partial class 点圈钟
    {
        /// <summary>点圈钟样式</summary>
        public class PC比例
        {            
            /// <summary>中圈半径比例</summary>
            public SGL 中圈半径比例 = 0.05F; internal SGL C => 中圈半径比例;
            /// <summary>中点半径比例</summary>
            public SGL 中点半径比例 = 0.025F; internal SGL P => 中点半径比例;
            /// <summary>粗线内径比例</summary>
            public SGL 粗线内径比例 = 0.7F; internal SGL B => 粗线内径比例;
            /// <summary>细线内径比例</summary>
            public SGL 细线内径比例 = 0.85F; internal SGL L => 细线内径比例;
            /// <summary>时针外径比例</summary>
            public SGL 时针外径比例 = 0.45F; internal SGL H => 时针外径比例;
            /// <summary>分针外径比例</summary>
            public SGL 分针外径比例 = 0.7F; internal SGL M => 分针外径比例;
            /// <summary>秒针外径比例</summary>
            public SGL 秒针外径比例 = 0.8F; internal SGL S => 秒针外径比例;
            /// <summary>秒环半径比例</summary>
            public SGL 秒环半径比例 = 0.04F; internal SGL F => 秒环半径比例;
            /// <summary>全局线宽比例。长宽几何平均=128时，1F=1线宽</summary>
            public SGL 全局线宽比例 = 1F; internal SGL W => 全局线宽比例;
            internal PC比例 () { } //0.0078125F;
        }
    }
}
