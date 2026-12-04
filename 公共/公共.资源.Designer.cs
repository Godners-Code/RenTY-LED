using System;
using System.Drawing;

namespace RTY
{
    /// <summary>一个强类型的资源类，用于查找本地化的字符串等。</summary>
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("System.Resources.Tools.StronglyTypedResourceBuilder", "18.0.0.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class RESX
    {
        private static global::System.Resources.ResourceManager resourceMan;
        private static global::System.Globalization.CultureInfo resourceCulture;
        [global::System.Diagnostics.CodeAnalysis.SuppressMessageAttribute("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal RESX () { }

        /// <summary>返回此类使用的缓存的 ResourceManager 实例。</summary>
        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        public static global::System.Resources.ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(resourceMan, null))
                {
                    global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("RTY.公共.资源", typeof(RESX).Assembly);
                    resourceMan = temp;
                }
                return resourceMan;
            }
        }

        /// <summary>重写当前线程的 CurrentUICulture 属性，对使用此强类型资源类的所有资源查找执行重写。</summary>
        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        public static global::System.Globalization.CultureInfo Culture
        { get => resourceCulture; set => resourceCulture = value; }

        /// <summary>查找类似于 (图标) 的 System.Drawing.Icon 类型的本地化资源。</summary>
        public static Icon 主图标
        {
            get
            {
                Object obj = ResourceManager.GetObject("主图标", resourceCulture);
                return ((Icon)(obj));
            }
        }
    }
}
