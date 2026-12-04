namespace RTY
{
    public static partial class CM
    {
        public static partial class CV
        {
            /// <summary>整数转布尔</summary><param name="I">整数</param><returns>布尔值</returns>
            public static System.Boolean I2B (System.Int32 I) => System.Convert.ToBoolean(I);
            /// <summary>字符转整数</summary><param name="C">字符</param><returns>整数</returns>
            public static System.Int32 C2I (System.Char C) => System.Convert.ToInt32(C.ToString());
            /// <summary>提取单个数字（右起）</summary><returns>字符</returns>
            /// <param name="数字">数字</param><param name="位数">位数</param>
            public static System.String 右位字 (System.Int32 数字, System.Int32 位数)
                => $"{数字}".Substring($"{数字}".Length - 位数, 1);
            /// <summary>星期两字缩写</summary><param name="DT">输入值</param><returns>两字元组</returns>
            public static System.Tuple<System.String, System.String> DT2WS (System.DateTime DT)
            {
                switch (DT.DayOfWeek)
                {
                    case System.DayOfWeek.Monday: return System.Tuple.Create("M", "O");
                    case System.DayOfWeek.Tuesday: return System.Tuple.Create("T", "U");
                    case System.DayOfWeek.Wednesday: return System.Tuple.Create("W", "E");
                    case System.DayOfWeek.Thursday: return System.Tuple.Create("T", "H");
                    case System.DayOfWeek.Friday: return System.Tuple.Create("F", "R");
                    case System.DayOfWeek.Saturday: return System.Tuple.Create("S", "A");
                    case System.DayOfWeek.Sunday: return System.Tuple.Create("S", "U");
                    default: return System.Tuple.Create("空", "空");
                }
            }
        }
    }
}
