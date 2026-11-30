using System;
using System.Drawing;
using System.Windows.Forms;
using T时钟字符 = System.Collections.Generic.Dictionary<System.String, System.String>;
using T时钟计算 = System.Collections.Generic.Dictionary<
    System.String, System.Func<System.DateTime, System.String>>;

namespace RTY
{
    internal static class C静态
    {
        internal readonly static Padding 无间距 = new Padding(0);
        internal readonly static Color 默认亮色 = Color.FromArgb(255, 0, 0),
            默认背色 = Color.FromArgb(0,0,0), 默认暗色 = Color.FromArgb(64, 0, 0);
        internal const AutoScaleMode 不缩放 = AutoScaleMode.None;
        internal const ImeMode 无输入法 = ImeMode.Disable;
        internal readonly static DateTime 默认时钟 = new DateTime(2000, 1, 1, 0, 0, 0);
        private static class DT
        {
            internal static String Y1 (DateTime DT) => $"{DT.Year / 1000}";
            internal static String Y2 (DateTime DT) => $"{DT.Year / 100 % 10}";
            internal static String Y3 (DateTime DT) => $"{DT.Year / 10 % 10}";
            internal static String Y4 (DateTime DT) => $"{DT.Year % 10}";
            internal static String M1 (DateTime DT) => $"{DT.Month / 10}";
            internal static String M2 (DateTime DT) => $"{DT.Month % 10}";
            internal static String D1 (DateTime DT) => $"{DT.Day / 10}";
            internal static String D2 (DateTime DT) => $"{DT.Day % 10}";
            internal static String HH (DateTime DT) => $"{DT.Hour / 10}";
            internal static String HL (DateTime DT) => $"{DT.Hour % 10}";
            internal static String MH (DateTime DT) => $"{DT.Minute / 10}";
            internal static String ML (DateTime DT) => $"{DT.Minute % 10}";
            internal static String SH (DateTime DT) => $"{DT.Second / 10}";
            internal static String SL (DateTime DT) => $"{DT.Second % 10}";
            internal static String FH (DateTime DT) => $"{DT.Millisecond / 100}";
            internal static String FM (DateTime DT) => $"{DT.Millisecond / 10 % 10}";
            internal static String FL (DateTime DT) => $"{DT.Millisecond % 10}";
        }
        private readonly static T时钟计算 时钟计算 = new T时钟计算
        {
            { "Y1", DT.Y1 }, { "Y2", DT.Y2 }, { "Y3", DT.Y3 }, { "Y4", DT.Y4 },
            { "M1", DT.M1 }, { "M2", DT.M2 }, { "D1", DT.D1 }, { "D2", DT.D2 },
            { "HH", DT.HH }, { "HL", DT.HL }, { "MH", DT.MH }, { "ML", DT.ML },
            { "SH", DT.SH }, { "SL", DT.SL }, { "FH", DT.FH }, { "FM", DT.FM }, { "FL", DT.FL }
        };
        internal static T时钟字符 时钟字符 (DateTime DT)
        {
            T时钟字符 S = new T时钟字符();
            foreach (String K in 时钟计算.Keys) S.Add(K, 时钟计算[K](DT)); return S;
        }
    }
}
