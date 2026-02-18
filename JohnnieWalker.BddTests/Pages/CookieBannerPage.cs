using System;
using OpenQA.Selenium;
using JohnnieWalker.BddTests.Support;

namespace JohnnieWalker.BddTests.Pages
{
    public class CookieBannerPage : BasePage
    {
        public CookieBannerPage(IWebDriver driver, TestSettings settings) : base(driver, settings)
        {
        }

        public void AcceptCookiesIfVisible()
        {
            try
            {
                var by1 = By.Id("onetrust-accept-btn-handler");
                var el = Driver.FindElements(by1);
                if (el.Count > 0 && el[0].Displayed)
                {
                    el[0].Click();
                    return;
                }

                var by2 = By.CssSelector("button[aria-label='accept cookies'], button[data-testid='accept-cookies']");
                var els = Driver.FindElements(by2);
                if (els.Count > 0)
                {
                    els[0].Click();
                }
            }
            catch (Exception)
            {
                // swallow - cookie banner may not be present
            }
        }
    }
}
