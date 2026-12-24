namespace Maui.Controls.Sample;

public class RefreshViewControlPage : NavigationPage
{
	private RefreshViewViewModel _viewModel;

	public RefreshViewControlPage()
	{
		_viewModel = new RefreshViewViewModel();
#if ANDROID
		BarTextColor = Colors.White;
#endif
		PushAsync(new RefreshViewControlMainPage(_viewModel));
	}
}

public partial class RefreshViewControlMainPage : ContentPage
{
	private RefreshViewViewModel _viewModel;

	public RefreshViewControlMainPage(RefreshViewViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
		SetScrollViewContent();
	}

	private async void NavigateToOptionsPage_Clicked(object sender, EventArgs e)
	{
		_viewModel.ResetToDefaults();
		ContentInteractionStatusLabel.Text = "Not Tapped";
		SetScrollViewContent();
		await Navigation.PushAsync(new RefreshViewOptionsPage(_viewModel));
	}

	private void SetScrollViewContent()
	{
		ScrollViewRefreshViewContainer.IsVisible = true;
		CollectionViewRefreshViewContainer.IsVisible = false;
	}

	private void SetCollectionViewContent()
	{
		ScrollViewRefreshViewContainer.IsVisible = false;
		CollectionViewRefreshViewContainer.IsVisible = true;
	}

	private void OnScrollViewContentClicked(object sender, EventArgs e)
	{
		SetScrollViewContent();
	}

	private void OnCollectionViewContentClicked(object sender, EventArgs e)
	{
		SetCollectionViewContent();
	}

	private void OnBoxContentTapped(object sender, TappedEventArgs e)
	{
		ContentInteractionStatusLabel.Text = "Tapped";
	}

	private void OnRefreshViewRefreshing(object sender, EventArgs e)
	{
		if (BindingContext is RefreshViewViewModel vm)
		{
			vm.RefreshEventStatusText = "Raised";
		}
	}

}
