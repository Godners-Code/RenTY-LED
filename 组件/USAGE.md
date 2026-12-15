# 组件类库使用说明

## 添加引用

在 WinForms 项目中添加项目引用：

1. 引用 `公共\公共.csproj`
2. 引用 `组件\组件.csproj`

在代码中使用 `RTY` 命名空间。

```csharp
using RTY;
using System;
using System.Drawing;
```

## 显示时间

```csharp
var clock = new 时间管();
clock.ForeColor = Color.Red;
clock.DarkColor = Color.FromArgb(64, 0, 0);
clock.BackColor = Color.Black;
clock.显示值 = DateTime.Now;
clock.亮间隔 = true;
Controls.Add(clock);
```

## 显示日期

```csharp
var date = new 日期管
{
    显示值 = DateTime.Now,
    ForeColor = Color.Cyan,
    DarkColor = Color.FromArgb(0, 64, 64),
    BackColor = Color.Black
};
```

## 显示计时值

```csharp
var stopwatch = new 时差管
{
    显示值 = TimeSpan.FromMilliseconds(12345),
    快闪值 = true,
    慢闪值 = false,
    ForeColor = Color.Yellow,
    DarkColor = Color.FromArgb(64, 64, 0),
    BackColor = Color.Black
};
```

负的 `TimeSpan` 会被组件归零，避免负计时显示。

## 显示毫秒

```csharp
var milliseconds = new 毫秒管
{
    显示值 = DateTime.Now,
    ForeColor = Color.Lime,
    DarkColor = Color.FromArgb(0, 64, 0),
    BackColor = Color.Black
};
```

## 使用单管控件

```csharp
var digit = new 数码管
{
    Name = "Digit1",
    显示值 = "8",
    ForeColor = Color.Red,
    DarkColor = Color.FromArgb(64, 0, 0),
    BackColor = Color.Black
};
```

设置 `显示值` 后可调用 `重绘()` 进行主动刷新；多数控件在属性更新时已自动重绘。
