using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace JohnnieWalker.BddTests.Support
{
    public class WaitHelper
    {
        private readonly IWebDriver _driver;
        private readonly TimeSpan _timeout;

        public WaitHelper(IWebDriver driver, int seconds)
        {
            _driver = driver;
            _timeout = TimeSpan.FromSeconds(seconds);
        }

        public WebDriverWait GetWait()
        {
            return new WebDriverWait(new SystemClock(), _driver, _timeout, TimeSpan.FromMilliseconds(200));
        }
    }
}
