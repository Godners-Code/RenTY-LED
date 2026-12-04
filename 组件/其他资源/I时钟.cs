namespace RTY
{
    /// <summary>时钟组合管</summary>
    public interface I时钟
    {
        /// <summary>控件名称</summary>
        /// <remarks>引用父类</remarks>
        System.String Name { get; set; }
        /// <summary>显示时钟</summary>
        System.DateTime 显示值 { get; set; }
        /// <summary>显示间隔</summary>
        System.Boolean 亮间隔 { get; set; }
        /// <summary>刷新显示</summary>
        void 重绘 ();
    }
}
