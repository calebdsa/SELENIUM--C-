using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Automation_Test_C_.Pages;
using System;

namespace Automation_Test_C_.Tests
{
    [TestClass]
    [DoNotParallelize]  // 👈 This ensures tests run sequentially
    public class LoginTests
    {
        private static IWebDriver? _driver;
        private static LoginPage? _loginPage;
        private static DashboardPage? _dashboardPage;

        [ClassInitialize]
        public static void ClassSetup(TestContext context)
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            _loginPage = new LoginPage(_driver);
            _dashboardPage = new DashboardPage(_driver);
        }

        [TestMethod]
        [Priority(1)]
        public void ValidLoginTest()
        {
            _loginPage!.Login("Admin", "admin123");
            string currentUrl = _driver!.Url;
            Assert.IsTrue(currentUrl.Contains("dashboard"),
                $"Expected to be on dashboard, but was on: {currentUrl}");
        }

        [TestMethod]
        [Priority(2)]
        public void DashBoardTest()
        {
            Assert.IsTrue(_dashboardPage!.VerifyDashboardSections(),
                "Dashboard sections are not displayed correctly");
        }

        [ClassCleanup]
        public static void ClassTeardown()
        {
            _driver?.Quit();
        }
    }
}
