using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace JohnnieWalker.BddTests.Support
{
    public static class DriverFactory
    {
        public static IWebDriver CreateDriver(TestSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            if (string.IsNullOrWhiteSpace(settings.Browser) || settings.Browser != "Chrome")
                throw new NotSupportedException("Currently only Chrome is supported in this factory.");

            new DriverManager().SetUpDriver(new ChromeConfig());

            var options = new ChromeOptions();
            if (settings.Headless)
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--window-size=1920,1080");
            }
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");

            var driver = new ChromeDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(settings.ImplicitWaitSeconds);
            return driver;
        }
    }
}
