using System.Globalization;

namespace Repro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		if (AutomatedCase.Name is string name && name.StartsWith("Workaround_", StringComparison.Ordinal))
		{
			DatePickerSlashFormatWorkaround.Apply();
		}

		return MauiApp.CreateBuilder().UseMauiApp<App>().Build();
	}
}

public class App : Application
{
	protected override Window CreateWindow(IActivationState? activationState) =>
		new(AutomatedCase.Name is string name ? AutomatedCase.CreatePage(name) : new ReproPage());

	// Set in code, so that nobody has to change the language of a simulator
	public static void UseCulture(string name) =>
		CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo(name);
}
