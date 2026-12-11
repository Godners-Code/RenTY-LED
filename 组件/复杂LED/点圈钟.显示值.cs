using System;
using static RTY.CM.ZV;

namespace RTY
{
    partial class 点圈钟
    {
        /// <summary>点圈钟显示值</summary>
        public class PC显示值
        {
            private DateTime _Value;
            /// <summary>显示值</summary>
            public DateTime Value { get => _Value; set { _Value = value; Calc(); } }
            /// <summary>小时值</summary>
            public Single 小时值; internal Single H => 小时值;
            /// <summary>分钟值</summary>
            public Single 分钟值; internal Single M => 分钟值;
            /// <summary>秒值</summary>
            public Single 秒值; internal Single S => 秒值;
            /// <summary>毫秒比例</summary>
            public Single 毫秒比例; internal Single F => 毫秒比例;
            private void Calc ()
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
            public String ToString (String Format) => Value.ToString(Format);
        }
    }
}
