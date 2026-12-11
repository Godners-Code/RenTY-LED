using System;

namespace RTY
{
    partial class 点圈钟
    {
        /// <summary>点圈钟样式</summary>
        public class PC比例
        {
            /// <summary>中圈半径比例</summary>
            public Single 中圈半径比例 = 0.05F; internal Single C => 中圈半径比例;
            /// <summary>中点半径比例</summary>
            public Single 中点半径比例 = 0.025F; internal Single P => 中点半径比例;
            /// <summary>粗线内径比例</summary>
            public Single 粗线内径比例 = 0.7F; internal Single B => 粗线内径比例;
            /// <summary>细线内径比例</summary>
            public Single 细线内径比例 = 0.85F; internal Single L => 细线内径比例;
            /// <summary>时针外径比例</summary>
            public Single 时针外径比例 = 0.45F; internal Single H => 时针外径比例;
            /// <summary>分针外径比例</summary>
            public Single 分针外径比例 = 0.7F; internal Single M => 分针外径比例;
            /// <summary>秒针外径比例</summary>
            public Single 秒针外径比例 = 0.8F; internal Single S => 秒针外径比例;
            /// <summary>秒环半径比例</summary>
            public Single 秒环半径比例 = 0.04F; internal Single F => 秒环半径比例;
            internal PC比例 () { }
        }
    }
}
