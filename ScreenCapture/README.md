# 屏幕抓取程序

每 5 秒自动抓取屏幕并保存为 PNG 图片的 C# 控制台程序。

## 运行环境

- .NET 8.0
- **Windows**：完整支持（使用 System.Drawing 和 GDI）
- **Linux/macOS**：System.Drawing 的屏幕抓取功能主要针对 Windows，在 Linux 上可能需要额外配置或使用其他方案

## 使用方法

```bash
# 构建
dotnet build

# 运行（截图保存到程序目录下的 Screenshots 文件夹）
dotnet run

# 指定保存目录
dotnet run -- /path/to/save/folder
```

## 功能说明

- 程序启动后立即截取第一张图
- 之后每隔 5 秒自动截取一次
- 截图文件命名格式：`screenshot_yyyyMMdd_HHmmss.png`
- 按 Enter 键退出程序
