using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core;
using Microsoft.Playwright;

namespace Tests.Fixtures
{
    public class BrowserFixture : IAsyncLifetime
    {

        private BrowserHost? _host;

        public async Task InitializeAsync() => _host = await BrowserHost.StartAsync();

        public async Task DisposeAsync()
        {
            if (_host is not null)
            {
                await _host.DisposeAsync();
            }
        }

        public Task<IBrowserContext> NewContextAsync() =>
            (_host ?? throw new InvalidOperationException("The browser fixture has not started.")).NewContextAsync();
    }
}