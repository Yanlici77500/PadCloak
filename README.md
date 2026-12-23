# PadCloak

**Hide your controllers from games, except the ones you choose.**

[Français](README.fr.md) · [**Download the latest version**](../../releases/latest)

![Controllers page: one hidden controller, one visible](docs/en-1.png)

Useful when a game sees your controller twice (for example with DS4Windows or reWASD), or when a second controller gets in the way.

**Languages:** English, French, Spanish, German, Italian, Polish, Portuguese (Brazil), Russian, Turkish.

## What it does

- **Hide a controller** with one switch, and choose the apps that can still see it.
- **Game profiles:** hide a controller only while a game is running. Steam and Epic games are found for you.
- **Play button:** waits until you replug the controller, then starts the game.
- **Controller test:** a drawing of your controller follows the sticks and buttons, and stick drift is measured in %, with a history to see if it gets worse.
- **Button test:** checks that every button, trigger and stick responds, handy before buying a used controller.
- **Keep only this one:** hides every other controller in one click.
- **Low battery alert.**
- **Double controller fix:** PadCloak spots tools such as DS4Windows and offers the right setup in one click.
- **"Why isn't it working?"** checks everything and tells you what to do.
- **One-click updates** that keep your settings.
- A three-step guide on first launch, dark and light themes.

| Game profiles | Controller test |
|---|---|
| ![Game profiles page](docs/en-2.png) | ![Controller test page](docs/en-3.png) |

## Install

1. Download one zip from [Releases](../../releases/latest) and extract it (not in Program Files):
   - `PadCloak-x.y-full.zip` (about 60 MB) works right away. **Take this one if you are not sure.**
   - `PadCloak-x.y.zip` (under 1 MB) needs the [.NET Desktop Runtime 8 (x64)](https://dotnet.microsoft.com/download/dotnet/8.0) or another version from 6 up.
2. Run `PadCloak.exe` and follow the guide.
3. If PadCloak says HidHide is missing, click **Install HidHide**, follow the steps, then restart the PC.

For Windows 10 or 11, 64-bit.

## Good to know

- PadCloak uses the [HidHide](https://github.com/nefarius/HidHide) driver by Nefarius Software Solutions, which does the actual hiding. Keep it installed. PadCloak is a separate project, not affiliated with or endorsed by Nefarius.
- After hiding a controller or allowing an app, unplug the controller and plug it back in.
- Close HidHide's own window while using PadCloak: the driver accepts one app at a time.
- The controller test works with Xbox controllers, DualShock 4, DualSense, and the Switch Pro Controller over Bluetooth. Direct PlayStation and Switch reading was written from their documented formats, without the real controllers at hand: please [report](../../issues) anything odd.
- The full version includes .NET 6, which Microsoft no longer updates. To use a supported .NET, take the small version.
- Apart from French and English, the translations have not been proofread by native speakers yet. Corrections are welcome in [Issues](../../issues).
- PadCloak is not code-signed, so Windows may show a warning the first time.
- **Privacy:** no account and no tracking. PadCloak only contacts GitHub, at startup and then once a day, to read the latest version number. You can turn this off in Settings. "Report a problem" opens a pre-filled GitHub page in your browser, without your names or games: nothing is sent until you submit it.

## Build

With the .NET SDK 6 or later:

```
dotnet publish PadCloak -c Release -o dist
dotnet publish PadCloak -c Release -p:Full=true -o dist-full   # with .NET included
dotnet run --project Tests
```

`PadCloak.exe --demo` lets you try the interface without touching the driver.

## License

[MIT](LICENSE) © Yanlici
