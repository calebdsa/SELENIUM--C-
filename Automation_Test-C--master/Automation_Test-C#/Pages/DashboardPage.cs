using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Automation_Test_C_.Pages
{
    public class DashboardPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public DashboardPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10)); // Explicit wait up to 10s
        }

        public bool VerifyDashboardSections()
        {
            try
            {
                // Wait for the dashboard layout to appear
                _wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("div.oxd-layout")));

                // Check if the main dashboard container has loaded
                _wait.Until(driver => driver.Url.Contains("dashboard"));

                // Verify text content for key dashboard widgets
                bool timeAtWork = _driver.PageSource.Contains("Time at Work");
                bool myActions = _driver.PageSource.Contains("My Actions");
                bool quickLaunch = _driver.PageSource.Contains("Quick Launch");

                // Log for clarity (optional)
                Console.WriteLine($"Time at Work visible: {timeAtWork}");
                Console.WriteLine($"My Actions visible: {myActions}");
                Console.WriteLine($"Quick Launch visible: {quickLaunch}");

                System.Threading.Thread.Sleep(8000);


              //  _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//span[text()='Admin']"))).Click();


                // Return true only if all are present
                return timeAtWork && myActions && quickLaunch;

            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Dashboard did not load within expected time.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error verifying dashboard: {ex.Message}");
                return false;

            }
        }


            public void NavigateToAdmin()
        {
            try
            {
                // Wait for and click Admin menu
                _wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//span[text()='Admin']"))).Click();
                System.Threading.Thread.Sleep(3000); // Wait for navigation
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to Admin: {ex.Message}");
                throw;
            }
        }
    }
        
}
