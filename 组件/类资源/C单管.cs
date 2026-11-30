using System;
using System.Collections.Generic;
using System.Drawing;

namespace RTY
{
    internal class C单管
    {
        internal readonly Single 默认宽度, 默认高度;
        internal readonly Size 默认大小;
        private readonly String 空值键;
        internal readonly Dictionary<String, String> 真值表;
        internal readonly String[] 显示范围;
        internal String 溢出字 (String 字) => 真值表.ContainsKey(字) ? 字 : 空值键;
        internal C单管 (Single 宽度, Single 高度, String 字符集, String 真值表_值, Char 值分隔符 = ',')
        {
            默认宽度 = 宽度; 默认高度 = 高度; 默认大小 = new Size((Int32)宽度, (Int32)高度);
            显示范围 = new String[字符集.Length];
            for (Int32 I = 0; I < 字符集.Length; I++) 显示范围[I] = 字符集.Substring(I, 1);
            String[] 真值值 = 真值表_值.Split(值分隔符);
            空值键 = 显示范围[0]; 真值表 = new Dictionary<String, String>();
            for (Int32 I = 0; I < 真值值.Length; I++) 真值表.Add(显示范围[I], 真值值[I]);
        }
        internal C单管 (Size 大小, String 字符集, String 真值表_值, Char 值分隔符 = ',')
        {
            默认宽度 = 大小.Width; 默认高度 = 大小.Height; 默认大小 = 大小;
            显示范围 = new String[字符集.Length];
            for (Int32 I = 0; I < 字符集.Length; I++) 显示范围[I] = 字符集.Substring(I, 1);
            String[] 真值值 = 真值表_值.Split(值分隔符);
            空值键 = 显示范围[0]; 真值表 = new Dictionary<String, String>();
            for (Int32 I = 0; I < 真值值.Length; I++) 真值表.Add(显示范围[I], 真值值[I]);
        }
    }
}
