using System.Globalization;

namespace Repro;

// REPRO_CASE is <Slash, Dash or Workaround>_<culture>. The app logs the native text, then quits.
static class AutomatedCase
{
	public static string? Name { get; } = Environment.GetEnvironmentVariable("REPRO_CASE");

	public static ContentPage CreatePage(string name)
	{
		var parts = name.Split('_');
		var (kind, cultureName) = (parts[0], parts[1]);
		App.UseCulture(cultureName);

		var format = kind is "Dash" ? DateText.DashFormat : DateText.SlashFormat;
		var datePicker = new DatePicker { Date = new DateTime(2026, 1, 2), Format = format };
		var label = new Label { Text = $"{name}: {format}" };

		var page = new ContentPage { Content = new VerticalStackLayout { Padding = 40, Spacing = 12, Children = { label, datePicker } } };
		page.Loaded += async (_, _) =>
		{
			try
			{
				await Task.Delay(2000);
				LogStage("shown");
				await TakePicture("shown");

				// Both changes make .NET MAUI write the text again
				datePicker.Date = new DateTime(2026, 3, 4);
				datePicker.TextColor = Colors.Blue;
				await Task.Delay(1000);
				LogStage("changed");
				await TakePicture("changed");

				Log("DONE");
			}
			catch (Exception e)
			{
				Log($"FAILED {e.ToString().ReplaceLineEndings(" | ")}");
			}

			Environment.Exit(0);
		};
		return page;

		void LogStage(string stage)
		{
			if (datePicker.Date is DateTime date)
			{
				Log(string.Create(CultureInfo.InvariantCulture, $"stage={stage} culture={CultureInfo.CurrentCulture.Name} date={date:yyyy-MM-dd} format=\"{format}\" text=\"{DateText.ReadShownText(datePicker)}\" expected=\"{DateText.GetExpectedText(date, format)}\""));
			}
		}

		// ci/run.sh takes a picture of the screen when it reads this line
		async Task TakePicture(string step)
		{
			Log($"STEP {step}");
			await Task.Delay(5000);
		}

		void Log(string line) => Console.WriteLine($"REPRO {name} {line}");
	}
}
