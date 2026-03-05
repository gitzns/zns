using System.Drawing;
using System.Drawing.Imaging;

namespace ScreenCapture;

class Program
{
    static void Main(string[] args)
    {
        // 创建截图保存目录（可在当前目录下的 Screenshots 文件夹）
        var screenshotDir = Path.Combine(AppContext.BaseDirectory, "Screenshots");
        if (args.Length > 0)
        {
            screenshotDir = args[0];
        }
        Directory.CreateDirectory(screenshotDir);

        Console.WriteLine($"屏幕截图将保存到: {screenshotDir}");
        Console.WriteLine("每 5 秒抓取一次屏幕，按 Enter 退出...\n");

        // 使用 Timer 每隔 5 秒执行一次截图
        using var timer = new System.Timers.Timer(5000);
        timer.Elapsed += (_, _) => CaptureScreen(screenshotDir);
        timer.AutoReset = true;
        timer.Start();

        // 立即执行第一次截图
        CaptureScreen(screenshotDir);

        // 保持程序运行
        Console.ReadLine();
    }

    static void CaptureScreen(string saveDirectory)
    {
        try
        {
            Rectangle bounds;
            try
            {
                bounds = System.Windows.Forms.Screen.PrimaryScreen?.Bounds
                    ?? new Rectangle(0, 0, 1920, 1080);
            }
            catch
            {
                bounds = new Rectangle(0, 0, 1920, 1080);
            }

            using var bitmap = new Bitmap(bounds.Width, bounds.Height);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
            }

            var fileName = $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            var filePath = Path.Combine(saveDirectory, fileName);
            bitmap.Save(filePath, ImageFormat.Png);

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 截图已保存: {fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 截图失败: {ex.Message}");
        }
    }
}
