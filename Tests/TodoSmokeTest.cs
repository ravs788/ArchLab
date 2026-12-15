using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core;
using Microsoft.Playwright;
using Pages;
using Tests.Fixtures;

namespace Tests
{
    public class TodoSmokeTest(BrowserFixture fixture)
    : IClassFixture<BrowserFixture>, IAsyncLifetime
{
        private IBrowserContext? _context;
        private TodoPage _todoPage = null!;
        public async Task DisposeAsync()
        {
            if(_context is not null)
            {
                await _context.CloseAsync();
            }
        }

        public async Task InitializeAsync()
        {
            _context = await fixture.NewContextAsync();
            _todoPage = new TodoPage(await _context.NewPageAsync());
        }

        [Fact]
        public async Task SmokeTest()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "todo.html");
            var response = await _todoPage.OpenAsync(new Uri(path).AbsoluteUri);
            Assert.Equal(200, response?.Status);
            Assert.Equal("Todo", await _todoPage.ReadHeadingAsync());
        }

        [Fact]
        public async Task TaskCanbeAddedandCompleted()
        {
             var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "todo.html");
            await _todoPage.OpenAsync(new Uri(path).AbsoluteUri);

            const string title = "Buy Milk";
            await _todoPage.AddTodoAsync(title);
            Assert.True(await _todoPage.IsVisibleAsync(title));
            await _todoPage.CompleteTodoAsync(title);
            Assert.True(await _todoPage.IsCompletedAsync(title));
        }


    }
}