namespace Repro;

static class Workaround
{
	// Material 3 accepts only exactly "HH:mm" as a custom 24-hour format, so a "HH.mm" or "HH:mm:ss" wouldn't do
	public static string ReplaceSingleHourFormat(string format) => format is "H:mm" ? "HH:mm" : format;
}
