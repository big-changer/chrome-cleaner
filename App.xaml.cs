using Microsoft.Extensions.DependencyInjection;

namespace ChromeHistoryCleaner;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell())
		{
			Width = 360,
			Height = 420,
			MinimumWidth = 300,
			MinimumHeight = 320,
		};
	}
}