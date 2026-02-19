using Microsoft.Extensions.DependencyInjection;

namespace Informatics.MauiDbClient;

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
			Title = "Lift2Live",
			Width = 1280,
			Height = 820,
			X = 120,
			Y = 80
		};
	}
}
