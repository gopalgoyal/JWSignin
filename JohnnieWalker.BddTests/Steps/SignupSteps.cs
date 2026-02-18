using System;
using TechTalk.SpecFlow;
using JohnnieWalker.BddTests.Pages;
using JohnnieWalker.BddTests.Support;
using FluentAssertions;

namespace JohnnieWalker.BddTests.Steps
{
    [Binding]
    public class SignupSteps
    {
        private readonly TestSettings _settings = GlobalTestContext.Settings!;
        private readonly OpenQA.Selenium.IWebDriver _driver = GlobalTestContext.Driver!;

        [Given("I navigate to the Johnnie Walker UK website")]
        public void GivenINavigateToTheJohnnieWalkerUKWebsite()
        {
            var home = new HomePage(_driver, _settings);
            home.Navigate();
        }

        [Given("I accept cookies if prompted")]
        public void GivenIAcceptCookiesIfPrompted()
        {
            var cookie = new CookieBannerPage(_driver, _settings);
            cookie.AcceptCookiesIfVisible();
        }

        [Given("I confirm I am of legal drinking age")]
        public void GivenIConfirmIAmOfLegalDrinkingAge()
        {
            var age = new AgeGatePage(_driver, _settings);
            age.CompleteAgeGateWithValidAge();
        }

        [When("I navigate to the sign up page")]
        public void WhenINavigateToTheSignUpPage()
        {
            var home = new HomePage(_driver, _settings);
            home.ClickSignUp();
        }

        [When("I enter valid registration details")]
        public void WhenIEnterValidRegistrationDetails()
        {
            var signup = new SignupPage(_driver, _settings);
            var unique = $"user_{Guid.NewGuid().ToString("N").Substring(0,8)}@example.com";
            signup.FillFirstName("Test");
            signup.FillLastName("User");
            signup.FillEmail(unique);
            signup.FillPassword("P@ssw0rd!23");
        }

        [When("I submit the sign up form")]
        public void WhenISubmitTheSignUpForm()
        {
            var signup = new SignupPage(_driver, _settings);
            signup.Submit();
        }

        [Then("I should see a successful registration message or account page")]
        public void ThenIShouldSeeASuccessfulRegistrationMessageOrAccountPage()
        {
            var signup = new SignupPage(_driver, _settings);
            signup.IsSignupSuccessful().Should().BeTrue();
        }

        [When("I submit the sign up form without entering details")]
        public void WhenISubmitTheSignUpFormWithoutEnteringDetails()
        {
            var signup = new SignupPage(_driver, _settings);
            signup.Submit();
        }

        [Then("validation messages should be displayed")]
        public void ThenValidationMessagesShouldBeDisplayed()
        {
            // look for common validation markers
            var els = _driver.FindElements(OpenQA.Selenium.By.CssSelector(".error, .field-error, .validation-message"));
            els.Count.Should().BeGreaterThan(0);
        }

        [When("I enter an underage date of birth")]
        public void WhenIEnterAnUnderageDateOfBirth()
        {
            var age = new AgeGatePage(_driver, _settings);
            age.CompleteAgeGateWithUnderage();
        }

        [Then("access to the site should be denied")]
        public void ThenAccessToTheSiteShouldBeDenied()
        {
            // simple heuristic: after underage submit, page should contain messages or stay on gate
            var els = _driver.FindElements(OpenQA.Selenium.By.CssSelector(".age-gate, .age-restriction, .underage, .error"));
            els.Count.Should().BeGreaterThan(0);
        }
    }
}
