using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace Pages
{
    public class TodoPage
    {
        private readonly IPage _page;

        public TodoPage(IPage page)
        {
            _page = page;
        }

        public async Task<IResponse?> OpenAsync(string url)
        {
            return await _page.GotoAsync(url);
        }

        public async Task<string?> ReadHeadingAsync() => await _page.Locator("h1").TextContentAsync();
    }
}