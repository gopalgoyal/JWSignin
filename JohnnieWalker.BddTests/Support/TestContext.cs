using OpenQA.Selenium;
using Microsoft.Extensions.Configuration;

namespace JohnnieWalker.BddTests.Support
{
    public static class GlobalTestContext
    {
        public static IConfiguration? Configuration { get; set; }
        public static TestSettings? Settings { get; set; }
        public static IWebDriver? Driver { get; set; }
    }
}
