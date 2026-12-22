using HackerNews.Core;

namespace HackerNews.Maui;

public class MauiBrowserService : IBrowserService
{
    public Task OpenAsync(string url) =>
        Browser.Default.OpenAsync(new Uri(url));
}