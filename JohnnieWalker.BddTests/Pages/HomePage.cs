using OpenQA.Selenium;
using JohnnieWalker.BddTests.Support;

namespace JohnnieWalker.BddTests.Pages
{
    public class HomePage : BasePage
    {
        private TestSettings _settings;

        public HomePage(IWebDriver driver, TestSettings settings) : base(driver, settings)
        {
            _settings = settings;
        }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl(_settings.BaseUrl);
        }

        public void ClickSignUp()
        {
            // Try common sign up link patterns
            var signUpBy = By.CssSelector("a[href*='register'], a[href*='signup'], a[title*='Register']");
            Click(signUpBy);
        }
    }
}
