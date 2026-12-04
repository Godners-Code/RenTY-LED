namespace RTY
{
    public static partial class CM
    {
        public static partial class MT
        {
            /// <summary>舍入整数</summary><param name="D">值</param><returns>整数</returns>
            public static System.Int32 IR (System.Double D) => (System.Int32)System.Math.Round(D);
            /// <summary>双向受限值</summary><returns>受限值</returns>
            /// <param name="Value">值</param><param name="Max">最大值</param><param name="Min">最小值</param>
            public static double BTW (System.Double Value, System.Double Max, System.Double Min) =>
                System.Math.Min(Max, System.Math.Max(Min, Value));
        }
    }
}
