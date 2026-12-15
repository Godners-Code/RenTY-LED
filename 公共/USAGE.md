# 公共类库使用说明

## 项目引用

在应用或组件项目中引用 `公共\公共.csproj`，并使用 `RTY` 命名空间。

静态导入示例：

```csharp
using static RTY.CM.CV;
using static RTY.CM.ST;
using static RTY.CM.ZV;
using static RTY.CM.MT;
```

## 零值与当前时间

```csharp
TimeSpan elapsed = 零时差;
DateTime baseTime = 零时钟;
DateTime now = 现在;
Padding margin = 无间距;
Size emptySize = 零大小;
```

## 窗口与颜色

```csharp
var form = new System.Windows.Forms.Form
{
    AutoScaleMode = 不缩放,
    FormBorderStyle = 无边框
};

System.Drawing.Color red = 造色(255, 0, 0);
System.Drawing.Color darkRed = 造色(64, 0, 0);
```

## 数值转换

```csharp
bool enabled = I2B(1);
int digit = C2I('7');
string lastDigit = 右位字(1234, 1);
```

## 星期缩写

```csharp
var names = DT2WS(DateTime.Now);
string shortName = names.Item1;
string alternateName = names.Item2;
```

## 数学辅助

```csharp
int rounded = IR(3.6);
byte color = BR(127.5);
double bounded = BTW(1.2, 1.0, 0.0);
double radians = DegToRad(180);
double degrees = RadToDeg(Math.PI);
```
