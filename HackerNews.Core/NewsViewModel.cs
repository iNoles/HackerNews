using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace HackerNews.Core;

public partial class NewsViewModel : ObservableObject
{
    private readonly NewsService _newsService;
    private readonly ILogger<NewsViewModel> _logger;
    private readonly IMainThreadDispatcher _dispatcher;
    private readonly IBrowserService _browser;

    private CancellationTokenSource? _refreshCts;

    public ObservableCollection<StoryModel> TopStoryCollection { get; } = [];

    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand<StoryModel> OpenStoryCommand { get; }

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    public event EventHandler<string>? InvalidStory;

    public NewsViewModel(
        NewsService newsService,
        ILogger<NewsViewModel> logger,
        IMainThreadDispatcher dispatcher,
        IBrowserService browser)
    {
        _newsService = newsService;
        _logger = logger;
        _dispatcher = dispatcher;
        _browser = browser;

        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
        OpenStoryCommand = new AsyncRelayCommand<StoryModel>(OpenStoryAsync);
    }

    public async Task RefreshAsync()
    {
        _refreshCts?.Cancel();
        var cts = _refreshCts = new CancellationTokenSource();
        var ct = cts.Token;

        IsRefreshing = true;

        try
        {
            var sortedStories = await FetchAndSortAsync(ct);

            await _dispatcher.RunOnMainThreadAsync(() =>
            {
                ApplyStories(sortedStories);
                return Task.CompletedTask;
            });
        }
        catch (OperationCanceledException)
        {
            // Superseded by a newer refresh; nothing to do.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while refreshing top stories.");
        }
        finally
        {
            IsRefreshing = false;

            if (ReferenceEquals(_refreshCts, cts))
            {
                cts.Dispose();
                _refreshCts = null;
            }
        }
    }

    private async Task OpenStoryAsync(StoryModel? story)
    {
        if (story is null) return;

        if (string.IsNullOrWhiteSpace(story.Url))
        {
            InvalidStory?.Invoke(this, "ASK HN articles have no URL");
            return;
        }

        await _browser.OpenAsync(story.Url);
    }

    private void ApplyStories(IReadOnlyList<StoryModel> stories)
    {
        TopStoryCollection.Clear();
        foreach (var story in stories)
        {
            TopStoryCollection.Add(story);
        }
    }

    private async Task<List<StoryModel>> FetchAndSortAsync(CancellationToken ct)
    {
        List<string> topStoryIds;
        try
        {
            var topStoriesJson = await _newsService.GetTopStoriesJsonAsync();
            topStoryIds = JsonSerializer.Deserialize<List<string>>(topStoriesJson) ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while fetching top stories.");
            return [];
        }

        var stories = new List<StoryModel>(topStoryIds.Count);
        foreach (var id in topStoryIds)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                var story = await _newsService.GetStoryAsync(id);
                stories.Add(story);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching story with ID: {StoryId}", id);
            }
        }

        return [.. stories.OrderByDescending(story => story.Score)];
    }
}