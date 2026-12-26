namespace Repro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>().Build();
}

public class App : Application
{
	// MainActivity sets it from the intent that ci/run.sh sends
	public static string? AutomatedCaseName { get; set; }

	protected override Window CreateWindow(IActivationState? activationState) =>
		new(AutomatedCaseName is string caseName ? AutomatedCase.CreatePage(caseName) : new ReproPage());
}
