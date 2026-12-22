using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace HackerNews.Core;

public interface IFirebaseService
{
    Task<string> GetTopStoriesJsonAsync();
    Task<StoryModel> GetStoryAsync(string id);
}

[ExcludeFromCodeCoverage]
public class FirebaseService(HttpClient http, ILogger<FirebaseService> logger) : IFirebaseService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<string> GetTopStoriesJsonAsync()
    {
        try
        {
            return await http.GetStringAsync("topstories.json").ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching top stories JSON from Firebase.");
            throw;
        }
    }

    public async Task<StoryModel> GetStoryAsync(string id)
    {
        try
        {
            var story = await http
                .GetFromJsonAsync<StoryModel>($"item/{id}.json", JsonOptions)
                .ConfigureAwait(false);

            if (story is null)
            {
                logger.LogWarning("Story {StoryId} was not found in Firebase.", id);
                throw new InvalidOperationException($"Story {id} was not found in Firebase.");
            }

            return story;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            logger.LogError(ex, "Error fetching story {StoryId} from Firebase.", id);
            throw;
        }
    }
}