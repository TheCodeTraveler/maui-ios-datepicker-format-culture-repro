using System.Globalization;
using UIKit;

namespace Repro;

static class DateText
{
	public const string SlashFormat = "ddd dd/MMM/yyyy";
	public const string DashFormat = "ddd dd-MMM-yyyy";

	public static string ReadShownText(DatePicker datePicker) =>
		datePicker.Handler?.PlatformView is UITextField textField ? textField.Text ?? string.Empty : throw new InvalidOperationException("The DatePicker has no native text field");

	// The current culture's names, with the separator that the format asks for
	public static string GetExpectedText(DateTime date, string format)
	{
		var culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
		if (format.Contains('/', StringComparison.Ordinal))
		{
			culture.DateTimeFormat.DateSeparator = "/";
		}

		return date.ToString(format, culture);
	}
}
