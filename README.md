# RenTY LED

RenTY LED 是一个基于 .NET Framework 4.7 和 Windows Forms 的 LED 风格时钟、倒计时与计时工具集。项目使用自绘控件提供数字管、冒号、底点、横杠、米字管及组合显示组件。

## 项目结构

| 项目 | 类型 | 说明 |
|---|---|---|
| [公共](公共/README.md) | 类库 | 数学、转换、样式、零值和资源等公共辅助能力 |
| [组件](组件/README.md) | 类库 | 单管 LED、组合 LED 和接口定义 |
| [倒数](倒数/README.md) | WinExe | 可设置秒数的倒计时应用 |
| [计时](计时/README.md) | WinExe | 秒表与正计时应用 |
| [静钟](静钟/README.md) | WinExe | 显示日期、星期、时分秒及毫秒的桌面时钟 |
| test2 | WinExe | 组件测试工程 |

命名空间统一为 `RTY`。

## 运行环境

- Windows
- .NET Framework 4.7
- Visual Studio（建议带 .NET 桌面开发工作负载）
- MSBuild（随 Visual Studio 或 Build Tools 提供）

## 构建

在 Visual Studio 中打开 `RenTY LED.slnx`，选择需要的配置后生成解决方案。

也可使用 MSBuild：

```powers
msbuild "RenTY LED.slnx" /t:Build /p:Configuration=Debug
```

生成的可执行文件位于各应用目录的 `bin\Debug` 或 `bin\Release` 下。

## 快速使用组件

在使用组件项目前先引用 `公共` 和 `组件` 项目。示例：

```csharp
using System;
using RTY;

var clock = new 时间管
{
    显示值 = DateTime.Now,
    ForeColor = System.Drawing.Color.Red,
    DarkColor = System.Drawing.Color.FromArgb(64, 0, 0),
    BackColor = System.Drawing.Color.Black
};
```

详细内容请参阅 [SUMMARY.md](SUMMARY.md)。
