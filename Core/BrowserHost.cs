using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Core
{
    public class BrowserHost
    {

        private static IPlaywright _playwright;
        private static IBrowser _browser;

        public static async Task<BrowserHost> StartAsync()
        {
            _playwright = await Playwright.CreateAsync();
            try
            {
                _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = false
                });
            }
            catch
            {
                _playwright.Dispose();
                throw;
            }
            return new BrowserHost();
        }

        public static async ValueTask DisposeAsync()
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

        public static Task<IBrowserContext> NewContextAsync()
        {
            return _browser.NewContextAsync(); // IBrowser
        }
    }
}