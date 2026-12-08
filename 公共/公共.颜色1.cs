using System;
using System.Drawing;
using System.Windows.Forms;
using TB3 = System.Tuple<System.Byte, System.Byte, System.Byte>;
using TB4 = System.Tuple<System.Byte, System.Byte, System.Byte, System.Byte>;
using TD3 = System.Tuple<System.Double, System.Double, System.Double>;
using TD4 = System.Tuple<System.Double, System.Double, System.Double, System.Double>;

namespace RTY
{
    public static partial class CM
    {
        public partial class CR1
        {
            private CR1 (TB3 T) { V.R = T.Item1; V.G = T.Item2; V.B = T.Item3; G.Run(V); }
            private static class J
            {
                internal static Double A (Byte V) => V / 255D; // Double To [0,1]
                internal static Byte B (Double V) //=> (Byte)(V * 255D); // [0,1] To Double
                    => (Byte)Math.Round(Math.Max(0D, Math.Min(1D, Double.IsNaN(V) ? 0D : V)) * 255D);
                internal static TB3 C (TD3 V) => // Tuple<Double * 3> To Tuple<[0,1] * 3>
                    Tuple.Create(B(V.Item1), B(V.Item2), B(V.Item3));
                internal static TB4 D (TD4 V) => // Tuple<Double * 4> To Tuple<[0,1] * 4>
                    Tuple.Create(B(V.Item1), B(V.Item2), B(V.Item3), B(V.Item4));
                internal static Double E (Double P, Double Q, Double T)
                {
                    if (T < 0D) T += 1D; if (T >= 1D) T -= 1D;
                    if (T < 1D / 6D) return P + (Q - P) * 6D * T;
                    if (T < 1D / 2D) return Q;
                    if (T < 2D / 3D) return P + (Q - P) * (2D / 3D - T) * 6D;
                    return P;
                }
                internal static Double F (Double V) =>
                    V <= 0.04045 ? V / 12.92 : Math.Pow((V + 0.055) / 1.055, 2.4);
                internal static Double G (Double V) =>
                    V > I ? Math.Pow(V, 1D / 3D) : (K * V + 16D) / 116D;
                internal static Double H (Double V) =>
                    V <= 0.0031308 ? 12.92 * V : 1.055 * Math.Pow(V, 1D / 2.4) - 0.055;
                internal const Double I = 216D / 24389D, K = 24389D / 27D;
                private static Double LL (Double A, Double B, Double C) => Math.Max(A, Math.Max(B, C));
                internal static Double L (TD3 V) => LL(V.Item1, V.Item2, V.Item3);
                private static Double MM (Double A, Double B, Double C) => Math.Min(A, Math.Min(B, C));
                internal static Double M (TD3 V) => MM(V.Item1, V.Item2, V.Item3);
                internal const Double Q = 0.436, R = 0.872, S = 0.615, T = 1.230;
                internal const Double X = 0.95047D, Y = 1D, Z = 1.08883D;
            }
            private class CValue
            {
                internal Byte R, G, B, C, M, Y, K, YY, U, V, H, S, L, LL, A, BB;
                internal TD3 RGB, YUV, HSL, LAB; internal TD4 CMYK;
            }
            private CValue V = new CValue();
            private static class G
            {
                private static void RGB (CValue V)
                { Double R = J.A(V.R), G = J.A(V.G), B = J.A(V.B); V.RGB = Tuple.Create(R, G, B); }
                private static void CMYK (CValue V)
                {
                    Double Max = J.L(V.RGB); Double K = 1D - Max, C, M, Y;
                    if (Max <= 1e-12) { C = 0D; M = 0D; Y = 0D; K = 1D; }
                    else { C = Max - V.RGB.Item1; M = Max - V.RGB.Item2; Y = Max - V.RGB.Item3; }
                    if (Max > 1e-12) { C /= Max; M /= Max; Y /= Max; }
                    V.C = J.B(C); V.M = J.B(M); V.Y = J.B(Y); V.K = J.B(K); 
                    V.CMYK = Tuple.Create(C, M, Y, K);
                }
                private static void YUV (CValue V)
                {
                    Double Y = 0.299 * V.RGB.Item1 + 0.587 * V.RGB.Item2 + 0.114 * V.RGB.Item3,
                        U = -0.14713 * V.RGB.Item1 - 0.28886 * V.RGB.Item2 + 0.436 * V.RGB.Item3,
                        VV =  0.615 * V.RGB.Item1 - 0.51499 * V.RGB.Item2 - 0.10001 * V.RGB.Item3;
                    Double UNorm = (U + J.Q) / J.R, VNorm = (VV + J.S) / J.T;
                    V.YY = J.B(Y); V.U = J.B(UNorm); V.V = J.B(VNorm);
                    V.YUV = Tuple.Create(Y, UNorm, VNorm);
                }
                private static void HSL (CValue V)
                {
                    Double Max = J.L(V.RGB), Min = J.M(V.RGB), Delta = Max - Min;
                    Double L = (Max + Min) / 2D, hDeg = 0D, S = 0D;
                    if (Delta > 1e-12)
                    {
                        Double Denom = 1D - Math.Abs(2D * L - 1D); S = Denom > 1e-12 ? Delta / Denom : 0D;
                        if (Max == V.RGB.Item1) hDeg = 60D * (((V.RGB.Item2 - V.RGB.Item3) / Delta) % 6D);
                        else if (Max == V.RGB.Item2) hDeg = 60D * (((V.RGB.Item3 - V.RGB.Item1) / Delta) + 2D);
                        else hDeg = 60D * (((V.RGB.Item1 - V.RGB.Item2) / Delta) + 4D);
                        if (hDeg < 0D) hDeg += 360D;
                    }
                    Double HNorm = hDeg / 360D;
                    V.H = J.B(HNorm); V.S = J.B(S); V.L = J.B(L); V.HSL = Tuple.Create(HNorm, S, L);
                }
                private static void LAB (CValue V)
                {
                    Double RL = J.F(V.RGB.Item1), GL = J.F(V.RGB.Item2), BL = J.F(V.RGB.Item3);
                    Double X = 0.4124564 * RL + 0.3575761 * GL + 0.1804375 * BL,
                        Y = 0.2126729 * RL + 0.7151522 * GL + 0.0721750 * BL,
                        Z = 0.0193339 * RL + 0.1191920 * GL + 0.9503041 * BL;
                    Double FX = J.G(X / J.X), FY = J.G(Y / J.Y), FZ = J.G(Z / J.Z);
                    Double LStar = 116D * FY - 16D, AStar = 500D * (FX - FY), BStar = 200D * (FY - FZ);
                    Double LNorm = LStar / 100D, ANorm = (AStar + 128D) / 255D, BNorm = (BStar + 128D) / 255D;
                    V.LL = J.B(LNorm); V.A = J.B(ANorm); V.BB = J.B(BNorm);
                    V.LAB = Tuple.Create(LNorm, ANorm, BNorm);
                }
                internal static void Run (CValue V) { RGB(V); CMYK(V); YUV(V); HSL(V); LAB(V); }
            }
            private static class F
            {
                internal static CR1 RGB (TB3 V) => new CR1(V);
                internal static CR1 CMYK (TB4 V)
                {
                    Double C = J.A(V.Item1), M = J.A(V.Item2), Y = J.A(V.Item3), K = J.A(V.Item4);
                    Double AK = 1D - K; Double R = (1D - C) * AK, G = (1D - M) * AK, B = (1D - Y) * AK;
                    return new CR1(J.C(Tuple.Create(R, G, B)));
                }
                internal static CR1 YUV (TB3 VV)
                {
                    Double YNorm = J.A(VV.Item1), UNorm = J.A(VV.Item2), VNorm = J.A(VV.Item3);
                    Double U = UNorm * J.R - J.Q, V = VNorm * J.T - J.S;
                    Double R = YNorm + 1.13983 * V, G = YNorm - 0.39465 * U - 0.58060 * V, B = YNorm + 2.03211 * U;
                    return new CR1(J.C(Tuple.Create(R, G, B)));
                }
                internal static CR1 HSL (TB3 V)
                {
                    Double H = J.A(V.Item1), S = J.A(V.Item2), L = J.A(V.Item3);
                    if (S <= 1e-12) return new CR1(J.C(Tuple.Create(L, L, L)));
                    Double Q = L < 0.5 ? L * (1D + S) : L + S - L * S, P = 2D * L - Q;
                    Double R = J.E(P, Q, H + 1D / 3D), G = J.E(P, Q, H), B = J.E(P, Q, H - 1D / 3D); 
                    return new CR1(J.C(Tuple.Create(R, G, B)));
                }
                internal static CR1 LAB (TB3 V)
                {
                    Double LStar = J.A(V.Item1) * 100D, AStar = J.A(V.Item2) * 255D - 128D,
                        BStar = J.A(V.Item3) * 255D - 128D;
                    Double FY = (LStar + 16D) / 116D, FX = FY + AStar / 500D, FZ = FY - BStar / 200D;
                    Double XR = FX * FX * FX > J.I ? FX * FX * FX : (116.0 * FX - 16.0) / J.K,
                        YR = LStar > J.K * J.I   ? FY * FY * FY   : LStar / J.K,
                        ZR= FZ * FZ * FZ > J.I ? FZ * FZ * FZ : (116.0 * FZ - 16.0) / J.K;
                    Double X = XR * J.X, Y = YR * J.Y, Z = ZR * J.Z;
                    Double RL =  3.2404542 * X - 1.5371385 * Y - 0.4985314 * Z,
                        GL = -0.9692660 * X + 1.8760108 * Y + 0.0415560 * Z,
                        BL =  0.0556434 * X - 0.2040259 * Y + 1.0572252 * Z;
                    Double R = J.H(RL), G = J.H(GL), B = J.H(BL);
                    return new CR1(J.C(Tuple.Create(R, G, B)));
                }
            }
            #region region RGB
            /// <summary>RGB模型 红</summary>
            public Byte Red { get => V.R; set { V.R = value; G.Run(V); } }
            /// <summary>RGB模型 绿</summary>
            public Byte Green { get => V.G; set { V.G = value; G.Run(V); } }
            /// <summary>RGB模型 蓝</summary>
            public Byte Blue { get => V.B; set { V.B = value; G.Run(V); } }
            /// <summary>RGB元组</summary>
            public TB3 RGB => J.C(V.RGB);
            /// <summary>从RGB模型构建</summary><returns>颜色对象</returns>
            /// <param name="Red">红</param><param name="Green">绿</param><param name="Blue">蓝</param>
            public static CR1 FromRGB (Byte Red, Byte Green, Byte Blue)
                => F.RGB(Tuple.Create(Red, Green, Blue));
            /// <summary>颜色</summary>
            public Color Color => Color.FromArgb(V.R, V.G, V.B);
            /// <summary>从颜色构建</summary><returns>颜色对象</returns><param name="Color">颜色</param>
            public static CR1 FromColor (Color Color)
                => F.RGB(Tuple.Create(Color.R, Color.G, Color.B));
            #endregion
            #region region CMYK
            /// <summary>CMYK模型 青色</summary>
            public Byte Cyan { get => V.C; set { V.C = value; G.Run(V); } }
            /// <summary>CMYK模型 洋红</summary>
            public Byte Megenta { get => V.M; set { V.M = value; G.Run(V); } }
            /// <summary>CMYK模型 黄色</summary>
            public Byte Yellow { get => V.Y; set { V.Y = value; G.Run(V); } }
            /// <summary>CMYK模型 黑色</summary>
            public Byte Black { get => V.K; set { V.K = value; G.Run(V); } }
            /// <summary>CMYK元组</summary>
            public TB4 CMYK => J.D(V.CMYK);
            /// <summary>从CMYK模型构建</summary><returns>颜色对象</returns>
            /// <param name="Cyan">青色</param><param name="Megenta">洋红</param>
            /// <param name="Yellow">黄色</param><param name="Black">黑色</param>
            public static CR1 FromCMYK (Byte Cyan, Byte Megenta, Byte Yellow, Byte Black)
                => F.CMYK(Tuple.Create(Cyan, Megenta, Yellow, Black));
            #endregion
            #region region YUV
            /// <summary>亮度</summary>
            public Byte Luminance { get => V.YY; set { V.YY = value; G.Run(V); } }
            /// <summary>蓝色差色度</summary>
            public Byte ChromaU { get => V.U; set { V.U = value; G.Run(V); } }
            /// <summary>红色差色度</summary>
            public Byte ChromaV { get => V.V; set { V.V = value; G.Run(V); } }
            /// <summary>YUV元组</summary>
            public TB3 YUV => J.C(V.YUV);
            /// <summary>从YUV模型构建</summary><returns>颜色对象</returns>
            /// <param name="Luminance">亮度</param><param name="ChromaU">蓝色差色度</param>
            /// <param name="ChromaV">红色差色度</param>
            public static CR1 FromYUV (Byte Luminance, Byte ChromaU, Byte ChromaV)
                => F.YUV(Tuple.Create(Luminance, ChromaU, ChromaV));
            #endregion
            #region region HSL
            /// <summary>HSL模型 色相</summary>
            public Byte Hue { get => V.H; set { V.H = value; G.Run(V); } }
            /// <summary>HSL模型饱和度</summary>
            public Byte Saturation { get => V.S; set { V.S = value; G.Run(V); } }
            /// <summary>HSL模型明度</summary>
            public Byte Lightness { get => V.L; set { V.L = value; G.Run(V); } }
            /// <summary>HSL元组</summary>
            public TB3 HSL => J.C(V.HSL);
            /// <summary>从HSL模型构建</summary><returns>颜色对象</returns>
            /// <param name="Hue">色相</param><param name="Saturation">饱和度</param>
            /// <param name="Lightness">明度</param>
            public static CR1 FromHSL (Byte Hue, Byte Saturation, Byte Lightness)
                => F.HSL(Tuple.Create(Hue, Saturation, Lightness));
            #endregion
            #region region LAB
            /// <summary>LAB模型 亮度分量</summary>
            public Byte Luma { get => V.LL; set { V.LL = value; G.Run(V); } }
            /// <summary>LAB模型 红绿轴色度</summary>
            public Byte AxisA { get => V.A; set { V.A = value; G.Run(V); } }
            /// <summary>LAB模型 黄蓝轴色度</summary>
            public Byte AxisB { get => V.BB; set { V.BB = value; G.Run(V); } }
            /// <summary>LAB元组</summary>
            public TB3 LAB => J.C(V.LAB);
            /// <summary>从LAB模型构建</summary><returns>颜色对象</returns>
            /// <param name="Luma">亮度分量</param><param name="AxisA">红绿轴色度</param>
            /// <param name="AxisB">黄蓝轴色度</param>
            public static CR1 FromLAB (Byte Luma, Byte AxisA, Byte AxisB)
                => F.LAB(Tuple.Create(Luma, AxisA, AxisB));
            #endregion
        }
    }
}