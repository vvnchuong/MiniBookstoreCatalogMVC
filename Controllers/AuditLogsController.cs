using Microsoft.AspNetCore.Mvc;

namespace BookstoreCatalog.Mvc.Controllers;

public class AuditLogsController : Controller
{
    public IActionResult Index()
    {
        var logDir = Path.Combine(Directory.GetCurrentDirectory(), "logs");
        var logs = new List<(string Time, string Level, string Message)>();

        if (Directory.Exists(logDir))
        {
            var today = DateTime.Now.ToString("yyyyMMdd");
            var logFile = Path.Combine(logDir, $"bookstore-{today}.txt");

            if (System.IO.File.Exists(logFile))
            {
                using var stream = new FileStream(logFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(stream);
                var content = reader.ReadToEnd();
                var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                
                foreach (var line in lines.TakeLast(50).Reverse())
                {
                    if (line.Length > 20)
                    {
                        var level = line.Contains("[INF]") ? "Information"
                                  : line.Contains("[WRN]") ? "Warning"
                                  : line.Contains("[ERR]") ? "Error"
                                  : "Information";
                        var time = line.Length > 10 ? line.Substring(1, 19) : "";
                        var msg = line.Length > 22 ? line.Substring(22) : line;
                        logs.Add((time, level, msg));
                    }
                }
            }
        }

        return View(logs);
    }
}