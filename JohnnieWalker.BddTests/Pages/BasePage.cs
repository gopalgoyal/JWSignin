using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using JohnnieWalker.BddTests.Support;

namespace JohnnieWalker.BddTests.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver Driver { get; }
        protected WebDriverWait Wait { get; }

        protected BasePage(IWebDriver driver, TestSettings settings)
        {
            Driver = driver ?? throw new ArgumentNullException(nameof(driver));
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(settings.ExplicitWaitSeconds));
        }

        protected void Click(By by)
        {
            Wait.Until(d => d.FindElement(by).Displayed);
            Driver.FindElement(by).Click();
        }

        protected void Type(By by, string text)
        {
            var el = Wait.Until(d => d.FindElement(by));
            el.Clear();
            el.SendKeys(text);
        }

        protected IWebElement WaitForVisible(By by)
        {
            return Wait.Until(d =>
            {
                var e = d.FindElement(by);
                return e.Displayed ? e : null;
            });
        }
    }
}
