using HackerNews.Core;
using Microsoft.Extensions.Logging;

namespace HackerNews.Maui;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// FirebaseService now depends on HttpClient — use IHttpClientFactory-backed registration.
		builder.Services.AddHttpClient<IFirebaseService, FirebaseService>(client =>
		{
			client.BaseAddress = new Uri("https://hacker-news.firebaseio.com/v0/");
			client.Timeout = TimeSpan.FromSeconds(15);
		});

		builder.Services.AddSingleton<NewsService>();
		builder.Services.AddSingleton<IMainThreadDispatcher, MainThreadDispatcher>();
		builder.Services.AddTransient<NewsViewModel>();
		builder.Services.AddSingleton<IBrowserService, MauiBrowserService>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}