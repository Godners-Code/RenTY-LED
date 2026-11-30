using System;
using System.Windows.Forms;
using static System.DayOfWeek;

namespace RTY
{
    public partial class 静钟 : Form
    {
        public 静钟 ()
        {
            构造(); 添加事件();
        }
        private DateTime DTNow = DateTime.Now;
        private String W1S
        {
            get
            {
                switch (DTNow.DayOfWeek)
                {
                    case Monday: return "M";
                    case Tuesday: return "T";
                    case Wednesday: return "W";
                    case Thursday: return "T";
                    case Friday: return "F";
                    case Saturday: return "S";
                    case Sunday: return "S";
                    default: return "空";
                }
            }
        }
        private String W2S
        {
            get
            {
                switch (DTNow.DayOfWeek)
                {
                    case Monday: return "O";
                    case Tuesday: return "U";
                    case Wednesday: return "E";
                    case Thursday: return "H";
                    case Friday: return "R";
                    case Saturday: return "A";
                    case Sunday: return "U";
                    default: return "空";
                }
            }
        }
        private void TimerMain_Tick (Object O, EventArgs E)
        {
            DTNow = DateTime.Now; LedW1.显示值 = W1S; LedW2.显示值 = W2S;
            LedDate.显示值 = DTNow; LedTime.显示值 = DTNow; LedMill.显示值 = DTNow;
            Boolean B = DTNow.Millisecond < 500; LedDate.亮间隔 = B; LedTime.亮间隔 = B;
            Int32 L = DTNow.Millisecond / 100 % 2; LedFlash.显示值 = L == 1 ? "亮" : "灭";
        }
    }
}
