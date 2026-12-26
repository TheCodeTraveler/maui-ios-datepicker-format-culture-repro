# .NET MAUI: a `DatePicker.Format` with "/" shows English day and month names on iOS

```csharp
// The current culture is fr-FR
new DatePicker { Date = new DateTime(2026, 1, 2), Format = "ddd dd/MMM/yyyy" };
// Expected: ven. 02/janv./2026
// Actual on iOS: Fri 02/Jan/2026
```

The same format with "-" instead shows `ven. 02-janv.-2026`.

Reported as https://github.com/dotnet/maui/issues/42475.

## Run it

On a Mac with Apple silicon, Xcode 27.2 and the .NET SDK 11.0.100 or a later 11.0.1xx:

```sh
dotnet workload install maui-ios --version 11.0.100.1
dotnet build -t:Run
```

This starts the app in an iOS simulator. The page sets the culture to `fr-FR` in code, so the simulator can stay in English. It shows both pickers, each with its expected and observed text. To try another culture, change `cultureName` in [`ReproPage.cs`](ReproPage.cs).

## Expected and actual

| Case | Format | Expected, fr-FR | Actual on iOS |
| --- | --- | --- | --- |
| Bug | `ddd dd/MMM/yyyy` | `ven. 02/janv./2026` | `Fri 02/Jan/2026` |
| Control | `ddd dd-MMM-yyyy` | `ven. 02-janv.-2026` | `ven. 02-janv.-2026` |
| Workaround | `ddd dd/MMM/yyyy` | `ven. 02/janv./2026` | `ven. 02/janv./2026` |

## Workaround

Copy [`Workaround.cs`](Workaround.cs) into your app and call `DatePickerSlashFormatWorkaround.Apply()` in `CreateMauiApp`. It writes the text again with the current culture and keeps "/" as "/".

## Automated run

```sh
dotnet build -c Release -o app
bash ci/run.sh app/Repro.app results
bash ci/check.sh results
```

`run.sh` needs the iOS 27.2 simulator runtime. It creates a simulator, starts the app once per case and deletes the simulator. The app logs the native text field's text, takes `Date` two months ahead, sets `TextColor`, and logs the text again.

The cases are bug, control and workaround, each in `fr-FR` and `de-DE`. The workflow fails unless all of these hold:

- With "/", the text is the English one.
- With "-", the text has the culture's names.
- With the workaround and "/", the text has the culture's names and keeps "/".

The app sets the culture only for its own process. Nothing on the runner is changed.

## Versions

- .NET SDK 11.0.101 on the runner, workload set 11.0.100.1
- Microsoft.Maui.Controls 11.0.20
- Xcode 27.2 and an iOS 27.2 simulator, on GitHub's `xcode-27` macOS runner
