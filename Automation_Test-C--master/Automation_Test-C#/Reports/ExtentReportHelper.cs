using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using System;
using System.IO;

namespace Automation_Test_C_.Reports
{
    public class ExtentReportHelper
    {
        private static ExtentReports _extent;
        private static ExtentTest _test;
        private static string _reportPath;
        public static bool IsInitialized { get; private set; }

        public static void InitializeReport()
        {
            if (IsInitialized) return;

            string projectPath = Directory.GetCurrentDirectory();
            _reportPath = Path.Combine(projectPath, "TestReports");

            if (!Directory.Exists(_reportPath))
                Directory.CreateDirectory(_reportPath);

            var sparkReporter = new ExtentSparkReporter(Path.Combine(_reportPath, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html"));
            sparkReporter.Config.DocumentTitle = "Automation Test Report";
            sparkReporter.Config.ReportName = "Selenium C# Test Results";
            sparkReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;

            _extent = new ExtentReports();
            _extent.AttachReporter(sparkReporter);

            _extent.AddSystemInfo("OS", Environment.OSVersion.VersionString);
            _extent.AddSystemInfo("Machine Name", Environment.MachineName);
            _extent.AddSystemInfo("User Name", Environment.UserName);
            _extent.AddSystemInfo(".NET Version", Environment.Version.ToString());

            IsInitialized = true;
        }

        public static void CreateTest(string testName)
        {
            _test = _extent.CreateTest(testName);
        }

        public static void LogInfo(string message)
        {
            _test?.Info(message);
            Console.WriteLine($"INFO: {message}");
        }

        public static void LogPass(string message)
        {
            _test?.Pass(message);
            Console.WriteLine($"PASS: {message}");
        }

        public static void LogFail(string message)
        {
            _test?.Fail(message);
            Console.WriteLine($"FAIL: {message}");
        }

        public static void LogWarning(string message)
        {
            _test?.Warning(message);
            Console.WriteLine($"WARNING: {message}");
        }

        // Use Base64 for embedded screenshots (WORKING VERSION)
        public static void AddScreenshot(IWebDriver driver, string title = "Screenshot")
        {
            try
            {
                string screenshotBase64 = CaptureScreenshotAsBase64(driver);
                _test?.AddScreenCaptureFromBase64String(screenshotBase64, title);
            }
            catch (Exception ex)
            {
                LogWarning($"Failed to add screenshot: {ex.Message}");
            }
        }

        public static void AddPassScreenshot(IWebDriver driver, string title = "Pass Screenshot")
        {
            try
            {
                string screenshotBase64 = CaptureScreenshotAsBase64(driver);
                _test?.Pass(title).AddScreenCaptureFromBase64String(screenshotBase64, title);
            }
            catch (Exception ex)
            {
                LogWarning($"Failed to add pass screenshot: {ex.Message}");
            }
        }

        public static void AddFailScreenshot(IWebDriver driver, string title = "Fail Screenshot")
        {
            try
            {
                string screenshotBase64 = CaptureScreenshotAsBase64(driver);
                _test?.Fail(title).AddScreenCaptureFromBase64String(screenshotBase64, title);
            }
            catch (Exception ex)
            {
                LogWarning($"Failed to add fail screenshot: {ex.Message}");
            }
        }

        private static string CaptureScreenshotAsBase64(IWebDriver driver)
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot screenshot = ts.GetScreenshot();
            return screenshot.AsBase64EncodedString;
        }

        // Optional: Keep for file saving
        private static string CaptureScreenshot(IWebDriver driver, string title)
        {
            string screenshotsDir = Path.Combine(_reportPath, "Screenshots");
            if (!Directory.Exists(screenshotsDir))
                Directory.CreateDirectory(screenshotsDir);

            string fileName = $"{title}_{DateTime.Now:yyyyMMdd_HHmmssfff}.png".Replace(" ", "_");
            string filePath = Path.Combine(screenshotsDir, fileName);

            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot screenshot = ts.GetScreenshot();
            screenshot.SaveAsFile(filePath);

            return filePath;
        }

        public static void FlushReport()
        {
            _extent?.Flush();
        }
    }
}