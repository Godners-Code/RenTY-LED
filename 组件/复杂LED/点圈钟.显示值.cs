using static RTY.CM.ZV;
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
        }
    }
}
