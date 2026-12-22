namespace HackerNews.Core;

public class NewsService(IFirebaseService firebase)
{
    public virtual Task<string> GetTopStoriesJsonAsync() =>
        firebase.GetTopStoriesJsonAsync();

    public virtual Task<StoryModel> GetStoryAsync(string topStoryId) =>
        firebase.GetStoryAsync(topStoryId);
}