using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using JohnnieWalker.BddTests.Support;

namespace JohnnieWalker.BddTests.Pages
{
    public class AgeGatePage : BasePage
    {
        private TestSettings _settings;

        public AgeGatePage(IWebDriver driver, TestSettings settings) : base(driver, settings)
        {
            _settings = settings;
        }

        public void CompleteAgeGateWithValidAge()
        {
            // If an age gate appears, prefer entering a full DOB; otherwise try separate fields.
            try
            {
                // Try common combined date inputs first
                var dobSelectors = new[] {
                    "input[name*='dob']",
                    "input[id*='dob']",
                    "input[name*='date']",
                    "input[id*='date']",
                    "input[name*='birth']",
                    "input[id*='birth']",
                    "input[placeholder*='DD']",
                    "input[placeholder*='dd']",
                    "input[placeholder*='Date']"
                };

                foreach (var sel in dobSelectors)
                {
                    var els = Driver.FindElements(By.CssSelector(sel));
                    if (els.Count > 0 && els[0].Displayed)
                    {
                        els[0].Clear();
                        els[0].SendKeys("01/01/1982");
                        ClickSubmitIfPresent();
                        return;
                    }
                }

                // Try separate day/month/year fields
                var yearEls = Driver.FindElements(By.CssSelector("select[name*='year'], input[name*='year'], select[id*='year'], input[id*='year']"));
                if (yearEls.Count > 0)
                {
                    var y = yearEls[0];
                    if (y.TagName.Equals("select", StringComparison.OrdinalIgnoreCase))
                    {
                        new SelectElement(y).SelectByText("1982");
                    }
                    else
                    {
                        y.Clear();
                        y.SendKeys("1982");
                    }
                }

                var monthEls = Driver.FindElements(By.CssSelector("select[name*='month'], input[name*='month'], select[id*='month'], input[id*='month']"));
                if (monthEls.Count > 0)
                {
                    var m = monthEls[0];
                    if (m.TagName.Equals("select", StringComparison.OrdinalIgnoreCase)) new SelectElement(m).SelectByText("1"); else { m.Clear(); m.SendKeys("1"); }
                }

                var dayEls = Driver.FindElements(By.CssSelector("select[name*='day'], input[name*='day'], select[id*='day'], input[id*='day']"));
                if (dayEls.Count > 0)
                {
                    var d = dayEls[0];
                    if (d.TagName.Equals("select", StringComparison.OrdinalIgnoreCase)) new SelectElement(d).SelectByText("1"); else { d.Clear(); d.SendKeys("1"); }
                }

                ClickSubmitIfPresent();
            }
            catch
            {
                // ignore - if there is no age gate, proceed
            }
        }

        public void CompleteAgeGateWithUnderage()
        {
            try
            {
                var yearBy = By.CssSelector("select[name*='year'], input[name*='year']");
                var yearEl = Driver.FindElements(yearBy);
                if (yearEl.Count > 0)
                {
                    yearEl[0].Clear();
                    yearEl[0].SendKeys("2015");
                }

                var monthBy = By.CssSelector("select[name*='month'], input[name*='month']");
                var monthEl = Driver.FindElements(monthBy);
                if (monthEl.Count > 0)
                {
                    monthEl[0].Clear();
                    monthEl[0].SendKeys("1");
                }

                var dayBy = By.CssSelector("select[name*='day'], input[name*='day']");
                var dayEl = Driver.FindElements(dayBy);
                if (dayEl.Count > 0)
                {
                    dayEl[0].Clear();
                    dayEl[0].SendKeys("1");
                }

                var submit = Driver.FindElements(By.CssSelector("button[type='submit'], button[data-testid='age-continue'], button[title*='Enter']"));
                if (submit.Count > 0)
                {
                    submit[0].Click();
                }
            }
            catch
            {
            }
        }

        private void ClickSubmitIfPresent()
        {
            var submit = Driver.FindElements(By.CssSelector("button[type='submit'], button[data-testid='age-continue'], button[title*='Enter'], button[class*='continue']"));
            if (submit.Count > 0 && submit[0].Displayed) submit[0].Click();
        }
    }
}
