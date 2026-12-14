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
            /// <summary>三值最大</summary><returns>最大值</returns>
            /// <param name="A"></param><param name="B"></param><param name="C"></param>
            public static System.Double Max3 (System.Double A, System.Double B, System.Double C)
                => System.Math.Max(A, System.Math.Max(B, C));
            /// <summary>三值最小</summary><returns>最小值</returns>
            /// <param name="A"></param><param name="B"></param><param name="C"></param>
            public static System.Double Min3 (System.Double A, System.Double B, System.Double C)
                => System.Math.Min(A, System.Math.Min(B, C));
            /// <summary>三值中数</summary><returns>中数</returns>
            /// <param name="A"></param><param name="B"></param><param name="C"></param>
            public static System.Double BTW (System.Double A, System.Double B, System.Double C) =>
                System.Math.Min(Max3(A, B, C), System.Math.Max(Min3(A, B, C), A));
            /// <summary>单精度正弦值</summary><param name="V"></param><returns></returns>
            public static System.Single SinF (System.Double V) => (System.Single)System.Math.Sin(V);
            /// <summary>单精度余弦值</summary><param name="V"></param><returns></returns>
            public static System.Single CosF (System.Double V) => (System.Single)System.Math.Cos(V);
            /// <summary>单精度反正切</summary><param name="Y"></param><param name="X"></param><returns></returns>
            public static System.Single AtanF (System.Double Y, System.Double X)
                => (System.Single)System.Math.Atan2(Y, X);
            /// <summary>单精度平方根</summary><param name="D"></param><returns></returns>
            public static System.Single SqrtF (System.Double D) => (System.Single)System.Math.Sqrt(D);
            /// <summary>角度转弧度</summary><param name="角度">角度</param><returns>弧度</returns>
            public static System.Double DegToRad (System.Double 角度) => 角度 * System.Math.PI / 180D;
            /// <summary>弧度转角度</summary><param name="弧度">弧度</param><returns>角度</returns>
            public static System.Double RadToDeg (System.Double 弧度) => 弧度 * 180D / System.Math.PI;
        }
    }
}
