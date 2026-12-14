using static RTY.CM.ZV;
using BOL = System.Boolean;
using CLR = System.Drawing.Color;
using SDT = System.DateTime;
using SGL = System.Single;
using STR = System.String;

namespace RTY
{
    partial class 点圈钟
    {
        /// <summary>点圈钟显示值</summary>
        public class PC显示值
        {
            private SDT _Value;
            /// <summary>显示值，不出发重绘</summary>
            public SDT Value { get => _Value; set { _Value = value; Calc(); } }
            /// <summary>小时值</summary>
            public SGL 小时值; internal SGL H => 小时值;
            /// <summary>分钟值</summary>
            public SGL 分钟值; internal SGL M => 分钟值;
            /// <summary>秒值</summary>
            public SGL 秒值; internal SGL S => 秒值;
            /// <summary>毫秒比例</summary>
            public SGL 毫秒比例; internal SGL F => 毫秒比例;
            internal void Calc ()
            {
                小时值 = (_Value.Hour % 12F) + (_Value.Minute / 60F);
                分钟值 = _Value.Minute + _Value.Second / 60F;
                秒值 = _Value.Second + _Value.Millisecond / 1000;
                毫秒比例 = _Value.Millisecond * 0.36F;
            }
            internal PC显示值 () => Value = 零时钟;
            /// <summary>返回表示当前对象的字符串</summary><returns>表示当前对象的字符串</returns>
            public override string ToString () => Value.ToString();
            /// <summary>返回表示当前对象的字符串</summary><returns>表示当前对象的字符串</returns>
            public STR ToString (STR Format) => Value.ToString(Format);
            internal static class 初始值
            {
                internal static readonly STR[] 名 = new STR[]  // 元素名称
                { "背景", "细线", "粗线", "时针", "分针", "秒针", "中圈", "中点", "秒环", "秒扇" };
                internal static readonly CLR[] 色   // 初始颜色 
                    = new CLR[] { CLR.Black, CLR.White, CLR.White, CLR.White,
                        CLR.White, CLR.Red, CLR.White, CLR.Black, CLR.Red, CLR.Red };
                internal static readonly SGL[] 宽   // 初始宽度
                    = new SGL[] { 1F, 1F, 3F, 3F, 2F, 1F, 1F, 1F, 1F, 1F };
                internal static readonly BOL[] 充 = new BOL[]   //初始填充
                { true, false, false, false, false, false, true, true, false, true };
                internal static readonly BOL[] 启 = new BOL[]   //初始启用
                { true, true, true, true, true, true, true, true, true, true };
            }
        }
    }
}
