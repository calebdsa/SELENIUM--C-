using OpenQA.Selenium;
using System;

namespace Automation_Test_C_.Pages
{
    public class PimPage
    {
        private IWebDriver _driver;

        public PimPage(IWebDriver driver)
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

            throw new Exception("Could not click Add button in PIM");
        }

        public bool AddEmployee()
        {
            System.Threading.Thread.Sleep(8000);

            // Fill First Name
            var firstNameInput = _driver.FindElement(By.XPath("//input[@class=\"oxd-input oxd-input--active orangehrm-firstname\"]"));
            firstNameInput.Click();
            firstNameInput.Clear();
            firstNameInput.SendKeys("wade");

            // Fill Middle Name
            var middleNameInput = _driver.FindElement(By.XPath("//input[@class=\"oxd-input oxd-input--active orangehrm-middlename\"]"));
            middleNameInput.Click();
            middleNameInput.Clear();
            middleNameInput.SendKeys("wilson");

            // Fill Last Name
            var lastNameInput = _driver.FindElement(By.XPath("//input[@class=\"oxd-input oxd-input--active orangehrm-lastname\"]"));
            lastNameInput.Click();
            lastNameInput.Clear();
            lastNameInput.SendKeys("xyz");

            // Click Save
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Check if employee was created
            System.Threading.Thread.Sleep(8000);
            return _driver.Url.Contains("pim/viewPersonalDetails");
        }

        public void NavigateToPim()
        {
            System.Threading.Thread.Sleep(5000);
            _driver.FindElement(By.XPath("//span[text()='PIM']")).Click();
            System.Threading.Thread.Sleep(5000);
        }

        public bool SearchEmployee()
        {
            System.Threading.Thread.Sleep(5000);

            // Enter full name in employee name search field
            var searchInput = _driver.FindElement(By.CssSelector("input[placeholder='Type for hints...']"));
            searchInput.Click();
            searchInput.Clear();
            searchInput.SendKeys("wade wilson xyz");

            // Click Search button
            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Check if employee was found
            System.Threading.Thread.Sleep(5000);
            var employeeRows = _driver.FindElements(By.CssSelector("div.oxd-table-row"));
            return employeeRows.Count > 1;
        }

        public bool DeleteEmployee()
        {
            System.Threading.Thread.Sleep(5000);

            try
            {
                // Click Delete button
                _driver.FindElement(By.XPath("//*[@class='oxd-icon bi-trash']")).Click();
                System.Threading.Thread.Sleep(2000);

                // Click Confirm Delete button
                _driver.FindElement(By.XPath("//*[text()=' Yes, Delete ']")).Click();
                System.Threading.Thread.Sleep(5000);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}