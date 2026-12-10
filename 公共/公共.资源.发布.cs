namespace RTY
{
    static partial class CM
    {
        static partial class RX
        {
            /// <summary>返回此类使用的缓存的 ResourceManager 实例</summary>
            public static System.Resources.ResourceManager ResourceManager => 公共_资源.ResourceManager;
            /// <summary>重写当前线程的 CurrentUICulture 属性，对使用此强类型资源类的所有资源查找执行重写。</summary>
            public static System.Globalization.CultureInfo Culture
            { get => 公共_资源.Culture; set => 公共_资源.Culture = value; }
            /// <summary>主图标</summary>
            public static System.Drawing.Icon 主图标 = 公共_资源.主图标;
        }
    }
}
