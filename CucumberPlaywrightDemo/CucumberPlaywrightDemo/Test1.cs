using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CucumberPlaywrightDemo
{
    [TestClass]
    public class Test1
    {
        private PlaywrightFactory _factory;

        [TestInitialize]
        public async Task Setup()
        {
            _factory = new PlaywrightFactory();
            // headless false to show browser; slowMo helps to observe actions
            await _factory.InitializeAsync(headlessOverride: false, slowMoOverride: 50);
        }

        [TestCleanup]
        public async Task Teardown()
        {
            if (_factory != null)
                await _factory.DisposeAsync();
        }

        [TestMethod]
        public async Task HomepageHasPlaywrightInTitleAndGetStartedLinkLinkingToTheIntroPage()
        {
            var page = _factory.Page;

            await page.GotoAsync("https://playwright.dev");

            // Verify title contains Playwright
            var title = await page.TitleAsync();
            StringAssert.Contains(title, "Playwright");

            var getStarted = page.Locator("text=Get Started");

            // Verify href attribute
            var href = await getStarted.GetAttributeAsync("href");
            Assert.AreEqual("/docs/intro", href);

            // Click and verify URL
            await getStarted.ClickAsync();
            await page.WaitForURLAsync(new Regex(".*intro"));
        }
    }
}
