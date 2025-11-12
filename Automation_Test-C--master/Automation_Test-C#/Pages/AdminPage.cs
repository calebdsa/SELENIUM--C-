using OpenQA.Selenium;
using System;

namespace Automation_Test_C_.Pages
{
    public class AdminPage
    {
        private IWebDriver _driver;

        public AdminPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickAddButton()
        {
            System.Threading.Thread.Sleep(5000);

            string[] selectors = {
                "//*[text()=' Add ']",
                "//*[normalize-space(text())='Add']",
                "//button[normalize-space(text())='Add']",
                "button.oxd-button--secondary"
            };

            foreach (var selector in selectors)
            {
                try
                {
                    if (selector.StartsWith("//"))
                    {
                        _driver.FindElement(By.XPath(selector)).Click();
                    }
                    else
                    {
                        _driver.FindElement(By.CssSelector(selector)).Click();
                    }
                    System.Threading.Thread.Sleep(3000);
                    return;
                }
                catch
                {
                    continue;
                }
            }

            throw new Exception("Could not click Add button");
        }

        public bool AddNewUser()
        {
            System.Threading.Thread.Sleep(8000);

            var dropdowns = _driver.FindElements(By.CssSelector("div.oxd-select-text"));

            // User Role - Select Admin
            if (dropdowns.Count > 0)
            {
                dropdowns[0].Click();
                System.Threading.Thread.Sleep(2000);
                _driver.FindElement(By.XPath("//div[@class='oxd-select-option']//span[text()='Admin']")).Click();
            }

            // Employee Name
            _driver.FindElement(By.XPath("//input[@placeholder='Type for hints...']")).SendKeys("John");
            System.Threading.Thread.Sleep(3000);
            var autocompleteOptions = _driver.FindElements(By.XPath("//div[@class='oxd-autocomplete-option']"));
            if (autocompleteOptions.Count > 0) autocompleteOptions[0].Click();

            // Status - Select Enabled
            if (dropdowns.Count > 1)
            {
                dropdowns[1].Click();
                System.Threading.Thread.Sleep(2000);
                _driver.FindElement(By.XPath("//div[@class='oxd-select-option']//span[text()='Enabled']")).Click();
            }

            // Username
            var usernameInput = _driver.FindElement(By.XPath("//div[contains(@class,'oxd-input-group')]//label[contains(text(),'Username')]/following::input[1]"));
            usernameInput.Click();
            usernameInput.Clear();
            usernameInput.SendKeys("testuser001");

            // Password - Use regular SendKeys with click first
            var passwordInput = _driver.FindElement(By.XPath("(//div[contains(@class,'oxd-input-group')]//label[contains(text(),'Password')]/following::input)[1]"));
            passwordInput.Click();
            passwordInput.Clear();
            passwordInput.SendKeys("Password123!");

            // Confirm Password - Use regular SendKeys with click first
            var confirmPasswordInput = _driver.FindElement(By.XPath("(//div[contains(@class,'oxd-input-group')]//label[contains(text(),'Confirm Password')]/following::input)[1]"));
            confirmPasswordInput.Click();
            confirmPasswordInput.Clear();
            confirmPasswordInput.SendKeys("Password123!");

            // Save
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Check if user was created
            System.Threading.Thread.Sleep(8000);
            return _driver.Url.Contains("viewSystemUsers");
        }

        public bool SearchForUser()
        {
            System.Threading.Thread.Sleep(5000);

            // Use regular SendKeys for search
            var searchInput = _driver.FindElement(By.XPath("//*[@id=\"app\"]/div[1]/div[2]/div[2]/div/div[1]/div[2]/form/div[1]/div/div[1]/div/div[2]/input"));
            searchInput.Click();
            searchInput.Clear();
            searchInput.SendKeys("testuser001");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            System.Threading.Thread.Sleep(5000);
            var userRows = _driver.FindElements(By.CssSelector("div.oxd-table-row"));
            return userRows.Count > 1;
        }

        public bool DeleteUserAccount()
        {
            System.Threading.Thread.Sleep(5000);

            try
            {
                _driver.FindElement(By.XPath("//*[@class='oxd-icon bi-trash']")).Click();
                System.Threading.Thread.Sleep(2000);
                _driver.FindElement(By.XPath("//*[text()=' Yes, Delete ']")).Click();
                System.Threading.Thread.Sleep(5000);
                return true;
            }//*[@class="oxd-icon bi-trash"]
            catch
            {
                return false;
            
        }
        }
    }
}