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
        private readonly ILocator _todoSearchInput;
        private readonly ILocator _todoAddButton;
        private ILocator TodoCheckbox(string title) =>
            _page.GetByRole(AriaRole.Checkbox, new() { Name = title, Exact = true });
        public TodoPage(IPage page)
        {
            _page = page;
            _todoSearchInput = _page.GetByLabel("New Todo", new() { Exact = true });
            _todoAddButton = _page.GetByRole(AriaRole.Button, new() { Name = "Add", Exact = true });
        }

        public async Task<IResponse?> OpenAsync(string url)
        {
            return await _page.GotoAsync(url);
        }

        public async Task<string?> ReadHeadingAsync() => await _page.Locator("h1").TextContentAsync();

        public async Task AddTodoAsync(string title)
        {
            await _todoSearchInput.FillAsync(title);
            await _todoAddButton.ClickAsync();
        }

        public async Task CompleteTodoAsync(string title)
        {
            var checkbox = TodoCheckbox(title);
            await checkbox.CheckAsync();
        }

        public async Task<bool> IsVisibleAsync(string title)
        {
            var checkbox = TodoCheckbox(title);
            return await checkbox.IsVisibleAsync();
        }

        public async Task<bool> IsCompletedAsync(string title)
        {
            var checkbox = TodoCheckbox(title);
            return await checkbox.IsCheckedAsync();
        }
    }
}