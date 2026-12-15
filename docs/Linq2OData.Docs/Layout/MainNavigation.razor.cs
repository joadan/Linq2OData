using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Linq2OData.Docs.Layout
{
    public partial class MainNavigation
    {
        /// <summary>Whether the sidebar is shown on small screens.</summary>
        [Parameter] public bool Open { get; set; }

        private bool dark;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                dark = await JS.InvokeAsync<string>("l2o.getTheme") == "dark";
                StateHasChanged();
            }
        }

        private async Task ToggleThemeAsync()
        {
            dark = !dark;
            await JS.InvokeVoidAsync("l2o.setTheme", dark ? "dark" : "light");
        }
    }
}
