using DateFormat = Android.Text.Format.DateFormat;

namespace Repro;

// The page for running the repro by hand
sealed class ReproPage : ContentPage
{
	public ReproPage()
	{
		var deviceClock = DateFormat.Is24HourFormat(Android.App.Application.Context) ? "24-hour" : "12-hour";
		var layout = new VerticalStackLayout { Padding = 24, Spacing = 8 };
		layout.Add(new Label { Text = $"Tap each time and look at the clock that opens. This device uses the {deviceClock} clock." });

		Add("H:mm", "Bug. Expected: a 24-hour clock. Observed: a clock with AM and PM.");
		Add("HH:mm", "Control. Expected and observed: a 24-hour clock.");
		Add("HH:mm:ss", "Expected: a 24-hour clock. Observed: 24-hour with Material 2, AM and PM with Material 3.");

		Content = new ScrollView { Content = layout };

		void Add(string format, string explanation)
		{
			layout.Add(new Label { Text = $"Format \"{format}\". {explanation}", Margin = new(0, 24, 0, 0) });
			layout.Add(new TimePicker { Time = new TimeSpan(19, 5, 0), Format = format });
		}
	}
}
