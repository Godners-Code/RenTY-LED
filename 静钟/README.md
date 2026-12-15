# 静钟

静钟是一个基于 Windows Forms 的无边框桌面时钟，目标框架为 .NET Framework 4.7。界面以 LED 风格显示当前日期、星期、时间和毫秒。

## 显示内容

- 日期：年、月、日
- 星期：两个字母的星期缩写
- 时间：时、分、秒
- 毫秒：三位毫秒数
- 闪烁指示灯：随当前时间更新

日期与时间之间隔按半秒节奏切换亮灭。星期缩写由当前日期计算。

## 构建与运行

在 Visual Studio 中打开 `RenTY LED.slnx`，生成解决方案后运行：

```text
静钟\bin\Debug\静钟.exe
```

也可使用 MSBuild 单独构建：

```powers
msbuild "静钟\静钟.csproj" /t:Build /p:Configuration=Debug
```

运行环境为 Windows 和 .NET Framework 4.7。

## 界面操作

- 在窗口或控件上按住鼠标并拖动，可移动时钟窗口。
- 在窗口或控件上滚动鼠标滚轮，可调整透明度；透明度范围为 30% 至 100%，每档变化 5%。
- 点击窗口或控件可退出应用。
