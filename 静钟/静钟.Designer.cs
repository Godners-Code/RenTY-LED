using System;
using System.Drawing;
using System.Windows.Forms;
using static RTY.Properties.Resources;

namespace RTY
{
    partial class 静钟
    {
        private 日期管 LedDate; private 时间管 LedTime; private 米字管 LedW1, LedW2;
        private 毫秒管 LedMill; private 单色灯 LedFlash; private Timer TimerMain;
        private void 构造子控件 ()
        {
            LedDate = new 日期管(); LedTime = new 时间管(); LedW1 = new 米字管(); LedW2 = new 米字管();
            LedMill = new 毫秒管(); LedFlash = new 单色灯(); TimerMain = new Timer();
        }
        private void 定义子控件 ()
        {
            LedDate.Location = new Point(5, 5); LedDate.Name = "LedDate"; LedDate.Size = new Size(325, 65);
            LedTime.Location = new Point(5, 75); LedTime.Name = "LedTime"; LedTime.Size = new Size(235, 65);
            LedW1.Location = new Point(350, 10); LedW1.Name = "LedW1"; LedW1.Size = new Size(30, 55);
            LedW2.Location = new Point(390, 10); LedW2.Name = "LedW2"; LedW2.Size = new Size(30, 55);
            LedMill.Location = new Point(310, 75); LedMill.Name = "LedMill"; LedMill.Size = new Size(110, 65);
            LedFlash.Location = new Point(285, 100); LedFlash.Name = "LedFlash"; LedFlash.Size = new Size(15, 15);
            Controls.Add(LedFlash); Controls.Add(LedW2); Controls.Add(LedW1);
            Controls.Add(LedDate); Controls.Add(LedTime); Controls.Add(LedMill);
            TimerMain.Enabled = true; TimerMain.Tick += new EventHandler(TimerMain_Tick);
        }
        private void 定义父控件 ()
        {
            AutoScaleMode = AutoScaleMode.None; FormBorderStyle = FormBorderStyle.None;
            BackColor = Color.Black; ForeColor = Color.Red; ClientSize = new Size(425, 145);
            Icon = 静钟ICON; Name = "静钟"; Text = "静钟"; Opacity = 0.7D;
        }
        private void 构造 () { 构造子控件(); 定义子控件(); 定义父控件(); }
    }
}
