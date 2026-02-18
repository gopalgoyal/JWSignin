using System;
using OpenQA.Selenium;
using JohnnieWalker.BddTests.Support;

namespace JohnnieWalker.BddTests.Pages
{
    public class SignupPage : BasePage
    {
        public SignupPage(IWebDriver driver, TestSettings settings) : base(driver, settings)
        {
        }

        public void FillFirstName(string firstName)
        {
            var by = By.Name("firstName");
            Type(by, firstName);
        }

        public void FillLastName(string lastName)
        {
            var by = By.Name("lastName");
            Type(by, lastName);
        }

        public void FillEmail(string email)
        {
            var by = By.Name("email");
            Type(by, email);
        }

        public void FillPassword(string password)
        {
            var by = By.Name("password");
            Type(by, password);
        }

        public void Submit()
        {
            var submitBy = By.CssSelector("button[type='submit'], button[data-testid='signup-submit'], input[type='submit']");
            Click(submitBy);
        }

        public bool IsSignupSuccessful()
        {
            try
            {
                var successBy = By.CssSelector("h1, h2, div.success, .account-page, .welcome");
                var els = Driver.FindElements(successBy);
                return els.Count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
