using System.Globalization;
using System.Reflection;
using Android.Widget;
using AView = Android.Views.View;
using AViewGroup = Android.Views.ViewGroup;
using DateFormat = Android.Text.Format.DateFormat;
using TimePicker = Microsoft.Maui.Controls.TimePicker;

namespace Repro;

// Opens one TimePicker and logs what it was given. ci/run.sh reads the open clock from the screen.
static class AutomatedCase
{
	public static ContentPage CreatePage(string name)
	{
		if (name is "culture-es-ES" or "workaround-es-ES")
		{
			CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-ES");
		}

		var picker = new TimePicker { Time = new TimeSpan(19, 5, 0) };
		var shortTimePattern = CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;

		switch (name)
		{
			case "default":
				break;
			case "HH-mm":
				picker.Format = "HH:mm";
				break;
			case "H-mm":
				picker.Format = "H:mm";
				break;
			case "HH-mm-ss":
				picker.Format = "HH:mm:ss";
				break;
			case "culture-es-ES":
				picker.Format = shortTimePattern;
				break;
			case "workaround-es-ES":
				picker.Format = Workaround.ReplaceSingleHourFormat(shortTimePattern);
				break;
			default:
				throw new InvalidOperationException(name);
		}

		var page = new ContentPage { Content = new VerticalStackLayout { Padding = 40, Spacing = 12, Children = { new Label { Text = name }, picker } } };
		var hasRun = false;
		page.Loaded += async (_, _) =>
		{
			if (hasRun)
			{
				return;
			}

			hasRun = true;
			try
			{
				await Task.Delay(2000);
				var handler = picker.Handler ?? throw new InvalidOperationException("No handler");
				var platformView = handler.PlatformView as AView ?? throw new InvalidOperationException("No native view");
				Log($"maui={typeof(TimePicker).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion} culture={CultureInfo.CurrentCulture.Name} shortTimePattern={shortTimePattern}");
				Log($"format={picker.Format} handler={handler.GetType().Name} fieldText={FindEditText(platformView)?.Text} deviceUses24HourClock={DateFormat.Is24HourFormat(platformView.Context)}");
				await TakePicture("field");

				picker.IsOpen = true;
				await Task.Delay(2000);
				// The script reads the clock while the app waits
				await TakePicture("clock");
				Log("DONE");
			}
			catch (Exception e)
			{
				Log($"FAILED {e}");
			}
		};
		return page;

		async Task TakePicture(string step)
		{
			Log($"STEP {step}");
			await Task.Delay(10_000);
		}

		void Log(string line) => Android.Util.Log.Info("REPRO", $"REPRO {name} {line}");
	}

	// With Material 3 the handler's view is a layout around the text field
	static EditText? FindEditText(AView view) => view switch
	{
		EditText editText => editText,
		AViewGroup group => Enumerable.Range(0, group.ChildCount)
			.Select(index => group.GetChildAt(index) is AView child ? FindEditText(child) : null)
			.FirstOrDefault(found => found is not null),
		_ => null
	};
}
