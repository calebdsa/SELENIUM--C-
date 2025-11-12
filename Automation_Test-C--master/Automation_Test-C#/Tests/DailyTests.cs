using Automation_Test_C_.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Automation_Test_C_.Tests
{
    [TestClass]
    public class DailyTests
    {
        private IWebDriver _driver;
        private LoginPage _loginPage;

        [TestInitialize]
        public void TestInitialize()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _loginPage = new LoginPage(_driver);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            _driver?.Quit();
        }

        [TestMethod]
        [TestCategory("Smoke")]
        public void Daily_SmokeTest()
        {
            _driver.Navigate().GoToUrl("https://example.com");
            Assert.IsTrue(_driver.Title.Length > 0);
        }

        [TestMethod]
        [TestCategory("Smoke")]
        public void Daily_LoginNavigation()
        {
            _driver.Navigate().GoToUrl("https://opensource-demo.orangehrmlive.com/");
            Assert.IsTrue(_driver.Title.Contains("OrangeHRM"));
        }
    }
}
