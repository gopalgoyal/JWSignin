using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using TechTalk.SpecFlow;
using JohnnieWalker.BddTests.Support;
using OpenQA.Selenium;
 

namespace JohnnieWalker.BddTests.Hooks
{
    [Binding]
    public sealed class Hooks
    {
        private readonly ScenarioContext _scenarioContext;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            GlobalTestContext.Configuration = config;
            var settings = new TestSettings();
            config.Bind(settings);
            GlobalTestContext.Settings = settings;

            var driver = DriverFactory.CreateDriver(settings);
            driver.Manage().Window.Maximize();
            GlobalTestContext.Driver = driver;
        }

        [AfterScenario]
        public void AfterScenario()
        {
            try
            {
                if (_scenarioContext.TestError != null && GlobalTestContext.Driver is ITakesScreenshot sc)
                {
                    var screenshot = sc.GetScreenshot();
                    var path = Path.Combine(Path.GetTempPath(), $"screenshot-{Guid.NewGuid()}.png");
                    screenshot.SaveAsFile(path);
                    GlobalTestContext.Driver?.Quit();
                    GlobalTestContext.Driver = null;
                    // attach path to test output
                    GlobalTestContext.Driver = null;
                    Console.WriteLine($"Saved failure screenshot: {path}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error taking screenshot: " + ex.Message);
            }
            finally
            {
                try { GlobalTestContext.Driver?.Quit(); } catch { }
                GlobalTestContext.Driver = null;
            }
        }
    }
}
