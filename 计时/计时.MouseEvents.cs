using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace RTY
{
    partial class 计时
    {
        private static class MouseEvents
        {
            private const Double MaxOpacity = 1D, MinOpacity = 0.3D; private static Object LastObject;
            private static Point FormLocation; private static Boolean OnMoving, LastMove;
            private static Double Between (Double Value, Double MAX, Double MIN) =>
                Math.Min(MAX, Math.Max(MIN, Value));
            private static Point MoveLocation (Object O, Point Mouse) =>
                new Point(Mouse.X - FormLocation.X - ((O is Form) ? 0 : (O as Control).Left),
                    Mouse.Y - FormLocation.Y - ((O is Form) ? 0 : (O as Control).Top));
            private static Form FindForm (Object O) => (O as Control).FindForm();
            internal static void MouseDown (Object O, MouseEventArgs E)
            { FormLocation = E.Location; OnMoving = true; }
            internal static void MouseMove (Object O, MouseEventArgs E)
            {
                if (!OnMoving) return; LastMove = true; LastObject = O;
                FindForm(O).DesktopLocation = MoveLocation(O, MousePosition);
            }
            internal static void MouseUp (Object O, MouseEventArgs E)
            { FindForm(O).DesktopLocation = MoveLocation(O, MousePosition); OnMoving = false; }
            internal static void MouseWheel (Object O, MouseEventArgs E)
            {
                Double D = FindForm(O).Opacity + Math.Sign(E.Delta) * 0.05D;
                FindForm(O).Opacity = Between(D, MaxOpacity, MinOpacity);
                ((计时)FindForm(O)).重绘();
            }
            internal static void MouseClick (Object O, Action A)
            { if (LastMove && LastObject == O) { LastMove = false; LastObject = O; } else A(); }
        }
        private void AddControlsEvents (Control C)
        {
            C.MouseDown += MouseEvents.MouseDown; C.MouseMove += MouseEvents.MouseMove;
            C.MouseUp += MouseEvents.MouseUp; C.MouseWheel += MouseEvents.MouseWheel;
        }
        private void 鼠标事件 () => Array.ForEach(new Control[]
        { this }.Concat(Controls.Cast<Control>()).ToArray(), AddControlsEvents);
    }
}
