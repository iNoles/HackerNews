using HackerNews.Core;

namespace HackerNews.Maui;

public partial class MainPage : ContentPage
{
	private readonly NewsViewModel _newsViewModel;

	public MainPage(NewsViewModel newsViewModel)
	{
		InitializeComponent();
		_newsViewModel = newsViewModel;
		BindingContext = _newsViewModel;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();

		// Only auto-refresh on first appearance; pull-to-refresh handles the rest.
		if (_newsViewModel.TopStoryCollection.Count == 0 && !_newsViewModel.IsRefreshing)
		{
			_newsViewModel.RefreshCommand.Execute(null);
		}
	}
}