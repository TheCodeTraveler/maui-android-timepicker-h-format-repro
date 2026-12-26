# .NET MAUI: Android `TimePicker` with `Format="H:mm"` opens a clock with AM and PM

```csharp
var timePicker = new TimePicker { Time = new TimeSpan(19, 5, 0), Format = "H:mm" };
// The field shows 19:05. The clock that opens has AM and PM, also on a device that uses the 24-hour clock.
```

`HH:mm` opens a 24-hour clock. With Material 3, only exactly `HH:mm` does: `HH:mm:ss` opens a clock with AM and PM too.

`H` is .NET's 24-hour hour without a leading zero, and `H:mm` is the short time pattern of cultures such as es-ES and ja-JP.

Reported as https://github.com/dotnet/maui/issues/42477.

## Run it

With the .NET SDK 11.0.100 or a later 11.0.1xx, and an Android emulator or device:

```sh
dotnet workload install maui-android --version 11.0.100.1
dotnet build -t:Run
```

For Material 3, add `-p:UseMaterial3=true`.

Tap each time and look at the clock that opens. Set the device to the 24-hour clock first, to see that the app doesn't follow it either.

## Expected and actual

| `Format` | Expected | Material 2 | Material 3 |
| --- | --- | --- | --- |
| `H:mm` | 24-hour clock | **AM and PM** | **AM and PM** |
| es-ES short time pattern (`H:mm`) | 24-hour clock | **AM and PM** | **AM and PM** |
| `HH:mm:ss` | 24-hour clock | 24-hour | **AM and PM** |
| `HH:mm` (control) | 24-hour clock | 24-hour | 24-hour |
| not set (control) | follows the device: 24-hour | 24-hour | 24-hour |

## Workaround

Use exactly `HH:mm`, as in [`Workaround.cs`](Workaround.cs). The field then shows a morning time as `07:05`, not `7:05`.

## Automated run

The [workflow](.github/workflows/repro.yml) runs on an API 36 emulator, once with Material 2 and once with Material 3. The device is set to the 24-hour clock, and set back afterwards.

[`ci/run.sh`](ci/run.sh) starts the app once per case. The app opens the `TimePicker` with `IsOpen = true`. The script takes pictures and reads from the screen whether the clock has AM and PM. [`ci/check.sh`](ci/check.sh) fails unless every row of the table above holds and the workaround opens a 24-hour clock.

Logs and pictures are in the run's artifacts.

## Versions

- .NET SDK 11.0.101 in the automated run, workload set 11.0.100.1
- Microsoft.Maui.Controls 11.0.20
- Android 16 (API 36) x86_64 emulator
