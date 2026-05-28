using System;
using System;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace CucumberPlaywrightDemo
{
    public sealed class PlaywrightFactory : IAsyncDisposable
    {
        public IPlaywright Playwright { get; private set; }
        public IBrowser Browser { get; private set; }
        public IBrowserContext Context { get; private set; }
        public IPage Page { get; private set; }

        /// <summary>
        /// Inicializa Playwright. Por defecto usa Headless = false (visible).
        /// También puede leer variables de entorno:
        /// - PLAYWRIGHT_HEADLESS (true/false) o PlaywrightHeadless (desde TestRunParameters)
        /// - PLAYWRIGHT_SLOWMO (ms) o PlaywrightSlowMo
        /// </summary>
        public async Task InitializeAsync(bool? headlessOverride = null, int? slowMoOverride = null)
        {
            // Determinar headless: override > env vars > default(false)
            bool headless = headlessOverride
                ?? TryReadBoolFromEnv("PLAYWRIGHT_HEADLESS")
                ?? TryReadBoolFromEnv("PlaywrightHeadless")
                ?? false;

            // Determinar slowMo: override > env vars > null
            int? slowMo = slowMoOverride
                ?? TryReadIntFromEnv("PLAYWRIGHT_SLOWMO")
                ?? TryReadIntFromEnv("PlaywrightSlowMo");

            Console.WriteLine($"[PlaywrightFactory] Headless={headless}, SlowMo={(slowMo.HasValue ? slowMo.Value.ToString() : "none")}");

            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

            var launchOptions = new BrowserTypeLaunchOptions
            {
                Headless = headless
            };

            if (slowMo.HasValue)
            {
                launchOptions.SlowMo = slowMo.Value;
            }

            // Lanzar Chromium visible por defecto
            Browser = await Playwright.Chromium.LaunchAsync(launchOptions);
            Context = await Browser.NewContextAsync();
            Page = await Context.NewPageAsync();
        }

        private static bool? TryReadBoolFromEnv(string name)
        {
            var v = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(v)) return null;
            if (bool.TryParse(v, out var b)) return b;
            return null;
        }

        private static int? TryReadIntFromEnv(string name)
        {
            var v = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(v)) return null;
            if (int.TryParse(v, out var i)) return i;
            return null;
        }

        public async ValueTask DisposeAsync()
        {
            if (Page != null) await Page.CloseAsync();
            if (Context != null) await Context.CloseAsync();
            if (Browser != null) await Browser.CloseAsync();
            Playwright?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}