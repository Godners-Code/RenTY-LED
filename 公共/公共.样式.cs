namespace RTY
{
    static partial class CM
    {
        static partial class ST
        {
            /// <summary>不缩放</summary>
            public const System.Windows.Forms.AutoScaleMode 不缩放 = System.Windows.Forms.AutoScaleMode.None;
            /// <summary>最小化</summary>
            public const System.Windows.Forms.FormWindowState 最小化 = System.Windows.Forms.FormWindowState.Minimized;
            /// <summary>无边框</summary>
            public const System.Windows.Forms.FormBorderStyle 无边框 = System.Windows.Forms.FormBorderStyle.None;
            /// <summary>无输入法</summary>
            public const System.Windows.Forms.ImeMode 无输入法 = System.Windows.Forms.ImeMode.Disable;
            /// <summary>创建颜色</summary><returns>颜色</returns>
            /// <param name="Red">红</param><param name="Green">绿</param><param name="Blue">蓝</param>
            public static System.Drawing.Color 造色 (System.Int32 Red, System.Int32 Green, System.Int32 Blue)
                => System.Drawing.Color.FromArgb(Red, Green, Blue);
        }
    }
}
