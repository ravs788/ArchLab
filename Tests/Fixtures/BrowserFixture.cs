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

        public async Task DisposeAsync() => await BrowserHost.DisposeAsync();

        public async Task InitializeAsync() => await BrowserHost.StartAsync();
        

        public Task<IBrowserContext> NewContextAsync() => BrowserHost.NewContextAsync();
    }
}