namespace HackerNews.Core;

public interface IBrowserService
{
    Task OpenAsync(string url);
}