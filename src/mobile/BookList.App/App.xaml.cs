namespace BookList.App;

public partial class App : Application
{
	public App()
	{
		try
		{
			InitializeComponent();

			UserAppTheme = AppTheme.Light;
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"App initialization error: {ex}");
			throw;
		}
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		try
		{
			return new Window(new AppShell());
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Window creation error: {ex}");
			throw;
		}
	}
}