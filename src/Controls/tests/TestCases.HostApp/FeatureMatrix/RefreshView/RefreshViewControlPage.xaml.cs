using System.Globalization;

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
	private static readonly IValueConverter _colorToHexConverter = new ColorToHexConverter();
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
		var boxView = new BoxView
		{
			HeightRequest = 100,
			WidthRequest = 200,
			HorizontalOptions = LayoutOptions.Center,
			AutomationId = "BoxContent"
		};
		boxView.SetBinding(BoxView.ColorProperty, nameof(RefreshViewViewModel.BoxViewColor));
		var tapGestureRecognizer = new TapGestureRecognizer();
		tapGestureRecognizer.Tapped += OnBoxContentTapped;
		boxView.GestureRecognizers.Add(tapGestureRecognizer);

		var refreshView = CreateRefreshView(new ScrollView
		{
			Content = boxView
		});

		RefreshViewContainer.Children.Clear();
		RefreshViewContainer.Children.Add(refreshView);
		SetRefreshViewStatusBindings(refreshView);
	}

	private void SetCollectionViewContent()
	{
		var collectionView = new CollectionView
		{
			AutomationId = "CollectionViewContent",
			ItemsSource = new List<string>
			{
				"Item 1", "Item 2", "Item 3", "Item 4", "Item 5",
				"Item 6", "Item 7", "Item 8", "Item 9", "Item 10"
			},
			ItemTemplate = new DataTemplate(() =>
			{
				var label = new Label
				{
					HorizontalOptions = LayoutOptions.Center,
					VerticalOptions = LayoutOptions.Center,
					FontSize = 16,
					Padding = new Thickness(10)
				};
				label.SetBinding(Label.TextProperty, ".");
				return label;
			})
		};

		var refreshView = CreateRefreshView(collectionView);

		RefreshViewContainer.Children.Clear();
		RefreshViewContainer.Children.Add(refreshView);
		SetRefreshViewStatusBindings(refreshView);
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

	private RefreshView CreateRefreshView(View content)
	{
		var refreshView = new RefreshView
		{
			AutomationId = "RefreshView",
			Content = content
		};

		refreshView.Refreshing += OnRefreshViewRefreshing;
		refreshView.SetBinding(RefreshView.CommandProperty, nameof(RefreshViewViewModel.Command));
		refreshView.SetBinding(RefreshView.CommandParameterProperty, nameof(RefreshViewViewModel.CommandParameter));
		refreshView.SetBinding(RefreshView.FlowDirectionProperty, nameof(RefreshViewViewModel.FlowDirection));
		refreshView.SetBinding(RefreshView.IsEnabledProperty, nameof(RefreshViewViewModel.IsEnabled));
		refreshView.SetBinding(RefreshView.IsRefreshEnabledProperty, nameof(RefreshViewViewModel.IsRefreshEnabled));
		refreshView.SetBinding(RefreshView.IsVisibleProperty, nameof(RefreshViewViewModel.IsVisible));
		refreshView.SetBinding(RefreshView.IsRefreshingProperty, nameof(RefreshViewViewModel.IsRefreshing));
		refreshView.SetBinding(RefreshView.RefreshColorProperty, nameof(RefreshViewViewModel.RefreshColor));
		refreshView.SetBinding(RefreshView.ShadowProperty, nameof(RefreshViewViewModel.Shadow));

		return refreshView;
	}

	private void SetRefreshViewStatusBindings(RefreshView refreshView)
	{
		IsRefreshingValueLabel.SetBinding(
			Label.TextProperty,
			new Binding(nameof(RefreshView.IsRefreshing), source: refreshView));
		IsRefreshEnabledValueLabel.SetBinding(
			Label.TextProperty,
			new Binding(nameof(RefreshView.IsRefreshEnabled), source: refreshView));
		RefreshColorValueLabel.SetBinding(
			Label.TextProperty,
			new Binding(nameof(RefreshView.RefreshColor), source: refreshView, converter: _colorToHexConverter));
	}

	private void OnRefreshViewRefreshing(object sender, EventArgs e)
	{
		if (BindingContext is RefreshViewViewModel vm)
		{
			vm.RefreshEventStatusText = "Raised";
		}
	}

	private sealed class ColorToHexConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
			value is Color color ? color.ToHex() : "null";

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
			throw new NotSupportedException();
	}
}
