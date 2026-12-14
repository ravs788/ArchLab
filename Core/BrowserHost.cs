using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Core
{
    public class BrowserHost : IAsyncDisposable
    {

        private readonly IPlaywright _playwright;
        private readonly IBrowser _browser;

        private BrowserHost(IPlaywright playwright, IBrowser browser)
        {
            _playwright = playwright;
            _browser = browser;
        }

        public static async Task<BrowserHost> StartAsync()
        {
            var playwright = await Playwright.CreateAsync();
            try
            {
                var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = false
                });
                return new BrowserHost(playwright, browser);
            }
            catch
            {
                playwright.Dispose();
                throw;
            }
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await _browser.CloseAsync(); // IBrowser
            }
            finally
            {
                _playwright.Dispose();       // IPlaywright
            }
        }

        public Task<IBrowserContext> NewContextAsync()
        {
            return _browser.NewContextAsync(); // IBrowser
        }
    }
}