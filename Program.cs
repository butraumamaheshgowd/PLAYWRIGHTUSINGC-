using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

class Program
{
    public static async Task Main()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false  // set true if you don’t want to see the browser
        });

        var page = await browser.NewPageAsync();
        await page.GotoAsync("https://playwright.dev/");

        Console.WriteLine("Page title: " + await page.TitleAsync());

        await browser.CloseAsync();
    }
}
