namespace RTY
{
    static partial class CM
    {
        static partial class MT
        {
            /// <summary>四舍五入整数</summary><param name="D">值</param><returns>整数</returns>
            public static System.Int32 IR (System.Double D) => (System.Int32)System.Math.Round(D);
            /// <summary>四舍五入字节值</summary><param name="D">值</param><returns>字节值</returns>
            public static System.Byte BR (System.Double D) => (System.Byte)System.Math.Round(D);
            /// <summary>三值最大</summary><returns></returns>
            /// <param name="A"></param><param name="B"></param><param name="C"></param>
            public static System.Double Max3(System.Double A, System.Double B, System.Double C)
                => System.Math.Max(A, System.Math.Max(B, C));
            /// <summary>双向受限值</summary><returns>受限值</returns>
            /// <param name="Value">值</param><param name="Max">最大值</param><param name="Min">最小值</param>
            public static System.Double BTW (System.Double Value, System.Double Max, System.Double Min) =>
                System.Math.Min(Max, System.Math.Max(Min, Value));
            /// <summary>角度转弧度</summary><param name="Degree">角度</param><returns>弧度</returns>
            public static System.Double DegToRad (System.Double Degree) => Degree * System.Math.PI / 180D;
            /// <summary>弧度转角度</summary><param name="Radius">弧度</param><returns>角度</returns>
            public static System.Double RadToDeg (System.Double Radius) => Radius * 180D / System.Math.PI;
        }
    }
}
