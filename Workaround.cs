using System.Globalization;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace Repro;

// Call Apply() once, in CreateMauiApp
static class DatePickerSlashFormatWorkaround
{
	public static void Apply()
	{
#if IOS && !MACCATALYST
		// .NET MAUI writes the text again when any of these three changes
		DatePickerHandler.Mapper.AppendToMapping(nameof(IDatePicker.Date), ShowDateInCurrentCulture);
		DatePickerHandler.Mapper.AppendToMapping(nameof(IDatePicker.Format), ShowDateInCurrentCulture);
		DatePickerHandler.Mapper.AppendToMapping(nameof(IDatePicker.TextColor), ShowDateInCurrentCulture);
#endif
	}

#if IOS && !MACCATALYST
	static void ShowDateInCurrentCulture(IDatePickerHandler handler, IDatePicker datePicker)
	{
		if (datePicker.Date is DateTime date && datePicker.Format is string format && format.Contains('/', StringComparison.Ordinal))
		{
			var culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
			culture.DateTimeFormat.DateSeparator = "/";

			handler.PlatformView.Text = date.ToString(format, culture);
			handler.PlatformView.UpdateCharacterSpacing(datePicker);
		}
	}
#endif
}
