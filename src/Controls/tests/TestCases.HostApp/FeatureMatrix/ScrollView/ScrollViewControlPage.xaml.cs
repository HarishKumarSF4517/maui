using System;
using Microsoft.Maui.Controls;

namespace Maui.Controls.Sample;

public class ScrollViewControlPage : NavigationPage
{
	private readonly ScrollViewViewModel _viewModel;

	public ScrollViewControlPage()
	{
		_viewModel = new ScrollViewViewModel();
		PushAsync(new ScrollViewControlMainPage(_viewModel));
	}
}

public partial class ScrollViewControlMainPage : ContentPage
{
	private readonly ScrollViewViewModel _viewModel;
	private bool _openingOptions;

	public ScrollViewControlMainPage(ScrollViewViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	private async void NavigateToOptionsPage_Clicked(object sender, EventArgs e)
	{
		if (_openingOptions)
			return;

		_openingOptions = true;
		try
		{
			// Reset both offsets before the default orientation disables horizontal scrolling.
			if (MyScrollView.ScrollX != 0 || MyScrollView.ScrollY != 0)
				await MyScrollView.ScrollToAsync(0, 0, false);
			_viewModel.ResetToDefaults();
			await Navigation.PushAsync(new ScrollViewOptionsPage(_viewModel), animated: false);
		}
		finally
		{
			_openingOptions = false;
		}
	}

	private void ScrollViewContent_SizeChanged(object sender, EventArgs e)
	{
		if (BindingContext is ScrollViewViewModel viewModel && sender is View content)
			viewModel.ContentSize = new Size(content.Width, content.Height);
	}


	private async void OnScrollToPositionButtonClicked(object sender, EventArgs e)
	{
		if (BindingContext is ScrollViewViewModel vm && sender is Button btn)
		{
			ScrollToPosition position = ScrollToPosition.MakeVisible;
			switch (btn.Text.ToLowerInvariant())
			{
				case "start":
					position = ScrollToPosition.Start;
					break;
				case "center":
					position = ScrollToPosition.Center;
					break;
				case "end":
					position = ScrollToPosition.End;
					break;
				case "visible":
					position = ScrollToPosition.MakeVisible;
					break;
			}
			if (vm.Content != null)
				await MyScrollView.ScrollToAsync(vm.Content, position, true);
		}
	}

	private void OnScrollViewScrollToRequested(object sender, ScrollToRequestedEventArgs e)
	{
		if (_openingOptions)
			return;

		if (BindingContext is ScrollViewViewModel vm)
		{
			vm.ScrollToRequestedText = "Raised";

			vm.RequestedScrollX = e.ScrollX;
			vm.RequestedScrollY = e.ScrollY;
			vm.RequestedPosition = e.Position;
			vm.RequestedAnimate = e.ShouldAnimate;
			vm.Mode = e.Mode;
			vm.RequestedElementTypeName = e.Element?.GetType().Name ?? string.Empty;
		}
	}

	private async void OnScrollToPixelClicked(object sender, EventArgs e)
	{
		double x = 150;
		double y = 300;
		await MyScrollView.ScrollToAsync(x, y, true);
	}
}
