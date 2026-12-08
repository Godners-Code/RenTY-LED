using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using static RTY.CM;
using static RTY.CM.MT;
using TD3 = System.Tuple<System.Double, System.Double, System.Double>;

namespace RTY
{
    static partial class CM
    {
        partial class CR
        {
            private Double R, G, B;

            /// <summary>返回当前颜色系统对象</summary>
            public Color ToColor => Color.FromArgb(BR(R * 255D), BR(G * 255D), BR(B * 255D));
            /// <summary>从颜色对象构造</summary><returns>颜色</returns><param name="Color">颜色对象</param>
            public static CR FromColor (Color Color) => new CR(Color.R / 255D, Color.G / 255D, Color.B / 255D);

            /// <summary>RGB颜色</summary>
            public struct RgbColor
            {
                ///<summary>默认值=黑色</summary>
                public static RgbColor Default = new RgbColor(0D, 0D, 0D);
                /// <summary>宏</summary>
                public Double Red { get; private set; }
                /// <summary>绿</summary>
                public Double Green { get; private set; }
                /// <summary>蓝</summary>
                public Double Blue { get; private set; }
                /// <summary>返回颜色的元组值，范围=[0,255]</summary><returns></returns>
                public Tuple<Int32, Int32, Int32> Value ()
                    => Tuple.Create(IR(Red * 255D), IR(Green * 255D), IR(Blue * 255D));
                /// <summary>构造函数</summary>
                /// <param name="Red">红</param><param name="Green">绿</param><param name="Blue">蓝</param>
                public RgbColor (Double Red, Double Green, Double Blue)
                { this.Red = Red; this.Green = Green; this.Blue = Blue; }
                /// <summary>返回当前对象的字符串</summary><returns></returns>
                public override String ToString () => $"R={Red:F4}, G={Green:F4}, B={Blue:F4}";
            }
            /// <summary>返回当前颜色的RGB对象</summary><returns></returns>
            public RgbColor ToRGB () => new RgbColor(R, G, B);
            /// <summary>从RGB模型构造</summary><returns>颜色</returns>
            /// <param name="Red">红</param><param name="Green">绿</param><param name="Blue">蓝</param>
            public static CR FromRGB (Double Red, Double Green, Double Blue)
                => new CR(Red / 255D, Green / 255D, Blue / 255D);

            /// <summary>CMYK颜色</summary>
            public struct CmykColor
            {
                /// <summary>默认值=黑色</summary>
                public static CmykColor Default = new CmykColor(0D, 0D, 0D, 1D);
                /// <summary>青色</summary>
                public Double Cyan { get; private set; }
                /// <summary>洋红</summary>
                public Double Megenta { get; private set; }
                /// <summary>黄色</summary>
                public Double Yellow { get; private set; }
                /// <summary>黑色</summary>
                public Double Black { get; private set; }
                /// <summary>返回颜色的元组值，范围=[0,100]</summary><returns></returns>
                public Tuple<Int32, Int32, Int32, Int32> Value ()
                    => Tuple.Create(IR(Cyan * 100D), IR(Megenta * 100D), IR(Yellow * 100D), IR(Black * 100D));
                /// <summary>构造函数</summary>
                /// <param name="Cyan">青色</param><param name="Megenta">洋红</param>
                /// <param name="Yellow">黄色</param><param name="Black">黑色</param>
                public CmykColor (Double Cyan, Double Megenta, Double Yellow, Double Black)
                { this.Cyan = Cyan; this.Megenta = Megenta; this.Yellow = Yellow; this.Black = Black; }
                /// <summary>返回当前对象的字符串</summary><returns></returns>
                public override String ToString () => $"C={Cyan:F4}, M={Megenta:F4}, Y={Yellow:F4}, K={Black:F4}";
            }
            /// <summary>返回当前颜色的CMYK对象</summary><returns></returns>
            public CmykColor ToCMYK ()
            {
                Double K = 1D - Max3(R, G, B); if (K == 1) return CmykColor.Default;
                Double D = 1D - K, C = (D - R) / D, M = (D - G) / D, Y = (D - B) / D;
                return new CmykColor(C, M, Y, K);
            }
            /// <summary>从CMYK模型构造</summary><returns>颜色</returns>
            /// <param name="Cyan">青色</param><param name="Megenta">洋红</param>
            /// <param name="Yellow">黄色</param><param name="Black">黑色</param>
            /// <param name="Range">CMYK值范围，默认=100</param>
            public static CR FromCMYK
                (Double Cyan, Double Megenta, Double Yellow, Double Black, Double Range = 100D)
            {
                Double C = Cyan / Range, M = Megenta / Range, Y = Yellow / Range, K = Black / Range;
                Double D = 1D - K, R = (1D - C) / K, G = (1D - M) / K, B = (1D - Y) / K; return new CR(R, G, B);
            }

            /// <summary>YUV颜色</summary>
            public struct YuvColor
            {
                /// <summary>默认值=黑色</summary>
                public static YuvColor Default = new YuvColor(1D, 0.5D, 0.5D);
                /// <summary>亮度（Y）</summary>
                public Double Luminance { get; private set; }
                /// <summary>蓝色差分量（U）</summary>
                public Double ChromaBlue { get; private set; }
                /// <summary>红色差分两（V）</summary>
                public Double ChromaRed { get; private set; }
                /// <summary>返回颜色的元组值，范围Y=[16,235]，范围U/V=[16,240]</summary><returns></returns>
                public Tuple<Int32, Int32, Int32> Value () => Tuple.Create(IR(Luminance * 220D + 16),
                    IR(ChromaBlue * 225 + 16), IR(ChromaRed * 225 + 16));
                /// <summary>从YUV模型构建</summary><returns>颜色对象</returns>
                /// <param name="Luminance">亮度</param><param name="ChromaBlue">蓝色差色度（U）</param>
                /// <param name="ChromaRed">红色差色度（V）</param>
                public YuvColor (Double Luminance, Double ChromaBlue, Double ChromaRed)
                { this.Luminance = Luminance; this.ChromaBlue = ChromaBlue; this.ChromaRed = ChromaRed; }
                /// <summary>返回当前对象的字符串</summary><returns></returns>
                public override String ToString () => $"R={Luminance:F4}, G={ChromaBlue:F4}, B={ChromaRed:F4}";
            }
            /// <summary>返回当前颜色的YUV对象</summary><returns></returns>
            public YuvColor ToYuv ()
            {
                Double Ycode = 16D + 65.481 * R + 128.553 * G + 24.966 * B,
                    Ucode = 128D - 37.797 * R - 74.203 * G + 112.000 * B,
                    Vcode = 128D + 112.000 * R - 93.786 * G - 18.214 * B;
                return new YuvColor(Ycode / 255D, Ucode / 255D, Vcode / 255D);
            }
            /// <summary>从YUV模型构建</summary><returns>颜色对象</returns>
            /// <param name="Luminance">亮度</param><param name="ChromaBlue">蓝色差色度</param>
            /// <param name="ChromaRed">红色差色度</param>
            public static CR FromYuv (Double Luminance, Double ChromaBlue, Double ChromaRed)
            {
                Double Y = (Luminance - 16D) / 219D, U = (ChromaBlue - 128D) / 224D,
                    V = (ChromaRed - 128D) / 224D;
                Double R = Y + 1.402 * V, G = Y - 0.344136 * U - 0.714136 * V, B = Y + 1.772 * U;
                return new CR(R, G, B);
            }

            /// <summary>HSL颜色</summary>
            public struct HslColor
            {
                /// <summary>默认值=黑色</summary>
                public static HslColor Default; ////
            }
            /// <summary>返回当前颜色的HSL对象</summary><returns></returns>
            public HslColor ToHSL()
            {
                return HslColor.Default; ////
            }
            /// <summary>从HSL模型构建</summary><returns>颜色对象</returns>
            /// <param name="Hue">色相</param><param name="Saturation">饱和度</param>
            /// <param name="Lightness">明度</param>
            public static CR FromHSL(Double Hue, Double Saturation, Double Lightness)
            {
                return null; ///////////
            }









            private CR () { R = 0; G = 0; B = 0; }
            private CR (Double R, Double G, Double B) { this.R = R; this.G = G; this.B = B; }













        }

    }
}
