using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Automation_Test_C_.Tests
{
    [TestClass]
    public class EdgeTests
    {
        private IWebDriver _driver;

        [TestInitialize]
        public void TestInitialize()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            _driver?.Quit();
        }

        [TestMethod]
        [TestCategory("Smoke")]
        public void SmokeTest_Basic()
        {
            _driver.Navigate().GoToUrl("https://example.com");
            string title = _driver.Title;
            Assert.IsNotNull(title);
        }

        [TestMethod]
        [TestCategory("Smoke")]
        public void SmokeTest_Simple()
        {
            Assert.AreEqual(1, 1);
        }
    }
}
