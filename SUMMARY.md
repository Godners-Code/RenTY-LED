# 文档目录

- [项目概览](README.md)
- [公共类库](公共/README.md)
  - [公共类库使用说明](公共/USAGE.md)
- [组件类库](组件/README.md)
  - [组件类库使用说明](组件/USAGE.md)
- [倒数应用](倒数/README.md)
- [计时应用](计时/README.md)
- [静钟应用](静钟/README.md)

## 模块关系

```text
倒数 / 计时 / 静钟
        |
        +--> 组件
               |
               +--> 公共
```

公共类库提供基础常量、转换、数学和样式辅助方法；组件类库基于公共类库构建 LED 控件；桌面应用引用公共类库和组件类库。

## 常用入口

| 需求 | 入口 |
|---|---|
| 环境要求与整体构建 | [README.md](README.md) |
| 公共辅助 API | [公共/README.md](公共/README.md) |
| 公共辅助调用示例 | [公共/USAGE.md](公共/USAGE.md) |
| LED 控件清单 | [组件/README.md](组件/README.md) |
| LED 控件集成示例 | [组件/USAGE.md](组件/USAGE.md) |
| 倒计时操作说明 | [倒数/README.md](倒数/README.md) |
| 正计时操作说明 | [计时/README.md](计时/README.md) |
| 静钟显示与操作说明 | [静钟/README.md](静钟/README.md) |
