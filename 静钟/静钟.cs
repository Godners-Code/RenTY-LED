using System;
using System.Windows.Forms;
using static RTY.CM.ZV;
using static RTY.CM.CV;
using T星期 = System.Tuple<System.String, System.String>;

namespace RTY
{
    public partial class 静钟 : Form
    {
        public 静钟 () => 构造();
        private DateTime DTNow = 现在; private T星期 星期;
        private void TimerMain_Tick (Object O, EventArgs E)
        {
            DTNow = 现在; 星期 = DT2WS(DTNow); LedDate.显示值 = DTNow;
            LedW1.显示值 = 星期.Item1; LedW2.显示值 = 星期.Item2;
            LedTime.显示值 = DTNow; LedMill.显示值 = DTNow;
            Boolean B = DTNow.Millisecond < 500; LedDate.亮间隔 = B; LedTime.亮间隔 = B;
            Int32 L = DTNow.Millisecond / 100 % 2; LedFlash.显示值 = L == 1 ? "亮" : "灭";
        }
    }
}
