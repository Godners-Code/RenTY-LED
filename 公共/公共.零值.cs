namespace RTY
{
    public static partial class CM
    {
        public static partial class ZV
        {
            /// <summary>零时差</summary>
            public readonly static System.TimeSpan 零时差 = System.TimeSpan.Zero;
            /// <summary>零时钟</summary>
            public readonly static System.DateTime 零时钟 = new System.DateTime(2000, 1, 1, 0, 0, 0);
            /// <summary>无间距</summary>
            public readonly static System.Windows.Forms.Padding 无间距 = new System.Windows.Forms.Padding(0);
            /// <summary>零大小</summary>
            public readonly static System.Drawing.Size 零大小 = System.Drawing.Size.Empty;
            /// <summary>空区域</summary>
            public static System.Drawing.Region 空区域 => new System.Drawing.Region();
            /// <summary>现在</summary>
            public static System.DateTime 现在 => System.DateTime.Now;
            /// <summary>空方法</summary>
            public static void 空方法 () { }
        }
    }
}
