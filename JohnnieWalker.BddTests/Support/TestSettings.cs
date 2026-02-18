using System;

namespace JohnnieWalker.BddTests.Support
{
    public class TestSettings
    {
        public string? BaseUrl { get; set; }
        public string? Browser { get; set; }
        public bool Headless { get; set; }
        public int ImplicitWaitSeconds { get; set; }
        public int ExplicitWaitSeconds { get; set; }
    }
}
