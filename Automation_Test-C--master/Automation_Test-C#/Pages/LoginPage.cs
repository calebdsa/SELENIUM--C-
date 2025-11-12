using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace Automation_Test_C_.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10)); // wait up to 10 seconds
        }

        public void Login(string username, string password)
        {
            // Navigate to the login page
            _driver.Navigate().GoToUrl("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");

            // Wait for the username field to be visible
            IWebElement usernameField = _wait.Until(ExpectedConditions.ElementIsVisible(By.Name("username")));
            usernameField.Clear();
            usernameField.SendKeys(username);

            // Wait for password field and fill
            IWebElement passwordField = _wait.Until(ExpectedConditions.ElementIsVisible(By.Name("password")));
            passwordField.Clear();
            passwordField.SendKeys(password);

            // Wait for and click login button
            IWebElement loginButton = _wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("button[type='submit']")));
            loginButton.Click();
        }

        // New method for edge testing - enter credentials without navigation
        public void EnterCredentials(string username, string password)
        {
            IWebElement usernameField = _wait.Until(ExpectedConditions.ElementIsVisible(By.Name("username")));
            usernameField.Clear();
            usernameField.SendKeys(username);

            IWebElement passwordField = _wait.Until(ExpectedConditions.ElementIsVisible(By.Name("password")));
            passwordField.Clear();
            passwordField.SendKeys(password);
        }

        // New method for edge testing - click login button only
        public void ClickLoginButton()
        {
            IWebElement loginButton = _wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("button[type='submit']")));
            loginButton.Click();
        }
    }
}