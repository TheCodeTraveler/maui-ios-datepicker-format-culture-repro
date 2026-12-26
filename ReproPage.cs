using System.Globalization;

namespace Repro;

// The page for running the repro by hand
sealed class ReproPage : ContentPage
{
	const string cultureName = "fr-FR";

	public ReproPage()
	{
		App.UseCulture(cultureName);

		var layout = new VerticalStackLayout { Padding = 24, Spacing = 8 };
		layout.Add(new Label { Text = $"The current culture is {cultureName}. Both pickers should show the day and month names in that language. Pick another date to try more." });

		AddDatePicker("Format with \"/\" (bug)", DateText.SlashFormat);
		AddDatePicker("Format with \"-\" (control)", DateText.DashFormat);

		Content = new ScrollView { Content = layout };

		void AddDatePicker(string title, string format)
		{
			var datePicker = new DatePicker { Date = new DateTime(2026, 1, 2), Format = format };
			var state = new Label { Margin = new(0, 0, 0, 24) };

			datePicker.Loaded += (_, _) => ShowState();
			// Dispatched, so that the native text is already updated
			datePicker.DateSelected += (_, _) => Dispatcher.Dispatch(ShowState);

			layout.Add(new Label { Text = $"{title}: {format}", FontAttributes = FontAttributes.Bold });
			layout.Add(datePicker);
			layout.Add(state);

			void ShowState()
			{
				if (datePicker.Date is DateTime date)
				{
					state.Text = string.Format(CultureInfo.InvariantCulture, "Expected: {0}\nObserved: {1}", DateText.GetExpectedText(date, format), DateText.ReadShownText(datePicker));
				}
			}
		}
	}
}
