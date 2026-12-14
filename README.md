# Americas Launcher for macOS

[![Donate on Donatello](https://img.shields.io/badge/Donate-Donatello-F59E0B?style=for-the-badge&logo=buymeacoffee&logoColor=white)](https://donatello.to/JzM1ckey)

**macOS (Apple Silicon) only** · Windows: use the original [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) · Linux: not supported

A Mac version of [Americas Launcher](https://github.com/isaac-btw/AmericasLauncher) by isaac-btw: a launcher
that sets up, updates and starts Xbox Series X|S (GDK) compatibility layers ("runners"). This fork rebuilds its
interface with [Avalonia](https://avaloniaui.net/) so it runs natively on Apple Silicon Macs (M1 and newer).

> **Work in progress.** The launcher's main runner is **MacBox GDK**; on a 16 GB Mac **WinMac** looks and fits best.
> The native BareMetalVI reaches the world too, at under 1 fps. See
> [Mac runners](#mac-runners).

> **Runners can disappear at any moment.** Many runner repositories have already been taken down from GitHub
> (DMCA requests), VIctory-macOS among them on 3 December 2026 (since 2.0.12 it is out of the list). A runner listed here may stop downloading or
> updating without warning; keep a copy of the one that works for you. The launcher shows the same notice.

> This project is intended **only for games you legally own**, unpacked on your own computer. Americas Launcher does
> **not** include, download, or distribute games, keys, or console SDK files.

![Americas Launcher for macOS - Home](docs/images/mac/home.png)

## Status

| Stage | What | State |
|---|---|---|
| 1 | The full interface on macOS: Home, Release Notes, Launch, Save, Folders, Port Status, Runners, Settings | ✅ Done |
| 1 | The 3.0.0 interface of the Windows launcher: grouped sidebar that folds into an icon rail, banners, one grouped Settings column | ✅ Done (3.0.0) |
| 2 | Installing, updating, starting and stopping Mac runners (MacBox GDK and its srt fork, WinMac and its 16 GB fork, Palmera, BareMetalVI) through their own scripts | ✅ Done |
| 2 | Port Status for Mac runners, from [MetalWatch-VI](https://metalwatch-vi.github.io/) | ✅ Done |
| 2 | The interface in English, Ukrainian, Russian, French or Spanish | ✅ Done |
| 2 | Quick Play, runner pages, the Save and Folders pages, Game Settings (F10 menu) | ✅ Done |
| 3 | A `.app` you can download ([Releases](https://github.com/JzM1ckey/AmericasLauncher-MacOS/releases)) that updates itself | ✅ Preview |

What works on the Mac:

- **The 3.0.0 interface**, as in the Windows launcher 3.0.0: a dark theme with one accent colour and a focus
  ring on every control. The sidebar groups the pages (General, Play, Library, More) with an icon for each; its
  menu button folds it into an icon rail and Launch's arrow folds the runner pages away (both are remembered).
  GitHub, Questions & Requests and Quit (which asks first) are at the bottom, and the title bar names the open page.
- **Quick Play** on Home: a banner over the game's own picture (`xbs_splash.png` from the Game Folder, else the
  launcher's art). Pick a runner once (MacBox GDK is recommended and picked already) and its settings, then it is
  just **Check Update**, **Build** and **Play**. Below it: the recommended runners for 16/18 GB and 24 GB Macs and
  what is planned next.
- **Release Notes:** every version on a timeline, the selected one in a reading pane.
- **Install / Update** a Mac runner: the launcher first checks your Mac (Apple Silicon, macOS 15+, Rosetta 2,
  Xcode command line tools, Homebrew, Apple's Game Porting Toolkit `.dmg` in Downloads, 15 GB free) and tells you
  exactly what to install. Then it downloads the runner with git and runs its own setup, with the output in the
  launcher's log. The first setup builds Wine and takes about an hour; it can be cancelled and resumed.
- **Launch / Stop Game:** starts the runner with your game folder and executable, Xbox Series S (the default,
  which uses less memory) or X, the runner's recommended settings for Apple Silicon and your own Launch Options.
  The recommended settings follow your Mac's memory: for BareMetalVI a 16 or 18 GB Mac gets a tighter texture
  budget than one with 24 GB or more. While the game runs, the Mac is kept awake, and the status shows its frame
  rate, the shaders still compiling and the Mac's free memory and swap, turning amber and then red before the
  game would slow to a crawl. Stop also shuts down the runner's Wine.
- **Benchmark** (VIctory-based Custom Runners): the runner's own benchmark mode in one click. The game passes its menus by
  itself, the character stands still, 120 world frames are measured after 60 warm-up frames, and the launcher
  shows the median frame time, p95, 1% low, draws and peak memory. Each result is saved with the settings it was
  made with in `~/Library/Application Support/AmericasLauncher/bench`, ready to compare or send to the runner's
  developers. A 16 GB M1 Pro measured 1.6 s a frame (0.62 fps) at about 1,800 draws.
- **Game controllers:** Xbox pads work as they are. DualSense and DualShock 4 pads are set up to reach the game as
  Xbox pads (Wine's `DisableHidraw`), which the launcher does in the runner's Wine prefix before a launch.
- **Runner pages:** every installed runner has its own line under Launch in the sidebar. Launch and the runner
  pages share one layout: a banner with the runner's name, state and buttons (Launch, Update Source / Install,
  Build, Xbox profile, upscaler; on a runner page also launch options, GitHub and Show in Finder) and a log that
  follows new lines only while it is scrolled to the end. For a runner with an F10 menu such as WinMac, Game
  settings holds the options of that menu (resolution, frame-rate cap, upscaler, frame generation and more) in
  tabs, saved to the same settings.ini.
- **Upscaler** per runner in Runner Settings: the game's own, AMD FSR (pick the folder with
  `amd_fidelityfx_upscaler_dx12.dll` in Settings), or Off. Palmera upscales with Apple's MetalFX by default (`PALMERA_FIDELITYFX_METALFX`, `PALMERA_METALFX_FG=0` turns frame generation off). MacBox GDK does its own upscaling with Apple's MetalFX:
  set `MACBOX_FIDELITYFX_METALFX` to `spatial` or `temporal` in its Launch Options (temporal resolves the
  dithered hair and glass that spatial leaves dotted).
- **Language:** English, Ukrainian, Russian, French or Spanish, picked in Settings (logs and release notes stay
  in English).
- **Port Status:** a leaderboard of every public Apple Silicon effort as [MetalWatch-VI](https://metalwatch-vi.github.io/) ranks
  it, from its JSON API (score, milestone, best fps, track, verification), with its changelog. When MetalWatch
  cannot be reached, [`data/mac-status.json`](data/mac-status.json) (kept by hand) is used.
  "What changed" shows that file's notes and each runner's latest commit from GitHub. Portwatch VI tracks only
  Windows runners, so it is not used on the Mac.
- **Save:** pick a runner from the list and see its save folder in its Wine prefix (MacBox GDK, its srt fork,
  WinMac and the VIctory-based runners each keep their own), with a button to open it in Finder. **Mods** is not
  available yet: no Apple Silicon runner loads mods.
- **Folders:** one compact row per runner with a status dot: its folder and build (branch and commit), with Add local folder (use a copy you already
  have), Move folder (for example to another disk) and Open folder. Paths with spaces are refused, since Wine's
  build breaks on them.
- **Launcher updates:** Settings > **Check for Updates** finds a newer Mac release here, and **Update Now**
  downloads it, checks its version and puts it in place of the old app, then opens it again. With **Auto Update**
  on, that happens as soon as the launcher opens.
- **Settings:** one column of groups with jump links at the top: Launcher (updates, language, review before
  build, pre-launch tips), Game (folder and executable), Runners (Custom Runner 1–3, forks of Mac runners),
  Launch Options and Storage & Cache.
  Runners are installed in `~/AmericasLauncher/runners` (a path without spaces, which Wine needs); settings in
  `~/Library/Application Support/AmericasLauncher`.

This fork leaves out what only makes sense on a Windows PC: the Windows runners, the Nvidia - VIctory page, the
AMD / Nvidia graphics card choice, `winget`, Visual Studio Build Tools and the D3D12 Agility SDK.

![A runner page](docs/images/mac/runnerpage.png)

![Settings](docs/images/mac/settings.png)

![Release Notes](docs/images/mac/releasenotes.png)

## Mac runners

Runners for Apple Silicon are separate community projects. Most run the console build through CrossOver Wine,
Rosetta 2 and Apple's D3DMetal (Game Porting Toolkit); native ones such as BareMetalVI run it in their own process
and draw straight to Metal. All of them are **experimental and not playable yet**.

| Runner | Based on | In the launcher | Repository |
|---|---|---|---|
| **MacBox GDK** (main) | Its own clean-room layer: CrossOver Wine with a native Metal backend | ✅ Install, update, launch; the main runner: first in the list, picked already in Quick Play and on the Launch page (experimental, new in 2.0.10). The launcher runs it as published. On a 16 or 18 GB Mac use WinMac instead (Experimental Patches were removed in 2.2.0) | [0xjohnnydev/macbox-gdk](https://github.com/0xjohnnydev/macbox-gdk) |
| MacBox GDK (srt fork) | [srt54558](https://github.com/srt54558/macbox-gdk)'s fork of MacBox, its `beta` branch | ✅ Install, update, launch, as published (no launcher patches). The launcher starts it with the fork's own memory preset for the Mac's memory (its `macbox.sh` presets: 16, 24-36, 48 or 64 GB+), the **Memory** button beside the Xbox profile picks another, and **Ray tracing** (on by default, also for MacBox GDK) can be turned off; `tools/macos/run.sh` alone applies only part of the 16 GB one. It has Metal fixes MacBox does not have yet; its beta branch fixed the dark interiors on a 16 GB M1 Pro. It shares MacBox's Wine build folder, so switching between the two can rebuild Wine's parts | [srt54558/macbox-gdk](https://github.com/srt54558/macbox-gdk) |
| WinMac | sahib453's MacBox fork with a native Metal backend and an F10 settings menu | ✅ Install, update, launch, as published. The first setup takes about an hour and needs the Game Porting Toolkit .dmg in Downloads | [sahib453/WinMac](https://github.com/sahib453/WinMac) |
| WinMac 16 GB | Dhwaj1108's WinMac fork tuned for 16 GB Macs (M5): graphics presets, a 30 FPS cap, render scale and a 720p UI memory patch | ✅ Install, update, launch; its recommended settings turn the tuning on (Settings > Recommended Settings). Same setup as WinMac: about an hour, Game Porting Toolkit .dmg in Downloads | [Dhwaj1108/WinMac-16GB](https://github.com/Dhwaj1108/WinMac-16GB) |
| Palmera | [maxritter](https://github.com/maxritter/palmera)'s runtime: CrossOver Wine, Rosetta 2, native Metal with MetalFX upscaling and frame generation (on by default, switch off with `PALMERA_METALFX_FG=0`), RDNA2 shaders compiled for Metal; scales its memory budget to 16 to 64 GB | ✅ Install, update, launch, as published (new in 2.2.6, experimental and untested in the launcher). Needs the Game Porting Toolkit .dmg in Downloads like MacBox; the first setup takes about an hour | [maxritter/palmera](https://github.com/maxritter/palmera) |
| BareMetalVI | VIctory, without Wine (native Metal) | ✅ Install, update, launch (experimental) | [BareMetalVI/BareMetalVI](https://github.com/BareMetalVI/BareMetalVI) |

![Runners](docs/images/mac/runners.png)

Removed because their repositories were taken down or blocked (December 2026): VIctory-macOS
(pragyaangaur/VIctory-macOS), VIctory Halfwave and Native VIctory for macOS. A Quick Play setup that used one asks
for another runner. On a 16 GB Mac memory is what holds every runner back; for MacBox see [below](#macbox-on-a-16-or-18-gb-mac). The first start after a runner update can show a black screen for about 10 minutes while
its shaders compile; later starts are quick.

BareMetalVI on the same Mac (Series S, 720p, 4-minute runs): once its shaders are cached it reaches the menus in
about 10 seconds and runs them at 30 fps, and with its 16 GB settings (a 2 GB texture budget) the world shows its
picture, at under 1 fps, until the GPU runs out of memory after about 4 minutes (the project's issue #8). The first
start compiles its shaders for about 2.5 minutes. It needs Apple's **Metal Shader Converter**: the launcher uses
Apple's install ([developer.apple.com/metal/shader-converter](https://developer.apple.com/metal/shader-converter/)),
else a copy in an installed VIctory-based runner's Wine, so with it installed nothing more is needed.
It also needs [rustup](https://rustup.rs).

### MacBox on a 16 or 18 GB Mac

MacBox as published asks for more memory than a 16 GB Mac has: the game's stream pool alone is sized for a
console (3977 MB as a Series S). On a 16 or 18 GB Mac use **WinMac**, which gives textures up when memory runs low
and keeps the picture sharp. Palmera also scales its memory budget to 16 GB Macs (it lists 16 GB as its minimum), so it is worth trying there for the higher frame rate its MetalFX frame generation aims at; it is new and untested in the launcher. (The Mriya runner of 2.2.0 to 2.2.3 has been removed.)

Before installing MacBox GDK (or a VIctory-based Custom Runner), download Apple's **Game Porting Toolkit** yourself: sign in at
[developer.apple.com](https://developer.apple.com/download/all/?q=game%20porting%20toolkit) (a free Apple account
works), download the newest Game Porting Toolkit `.dmg` (4.0 beta 3 or newer) and leave it unopened in Downloads,
or keep it anywhere and choose it in Settings > Custom Directories > Game Porting Toolkit. Once the runner is set
up, the `.dmg` is no longer needed. Apple does not allow it to be shared, so it cannot come with the launcher.

Runners are third-party projects built from source on your Mac. Review a runner's code before you run it.

## Download

Get the latest **`AmericasLauncher-macOS-<version>-arm64.zip`** from
[Releases](https://github.com/JzM1ckey/AmericasLauncher-MacOS/releases), open it and drag **Americas Launcher**
into **Applications**. .NET is included. From 1.9.13 on, the launcher updates itself (Settings > Check for
Updates, or Auto Update), so this is needed only once.

The app is not notarized by Apple, so the first time **right-click it → Open → Open**. If macOS says the app
"is damaged", run this once in Terminal and open it again:

```bash
xattr -dr com.apple.quarantine "/Applications/Americas Launcher.app"
```

## Requirements

- An Apple Silicon Mac (M1 or newer). Intel Macs are not supported.
- [.NET 10 SDK](https://dotnet.microsoft.com/download) only to build and run the launcher from source (the download includes .NET).

## Build and run

```bash
git clone https://github.com/JzM1ckey/AmericasLauncher-MacOS.git
cd AmericasLauncher-MacOS
dotnet run --project src/AmericasLauncher.Mac
```

Run the tests:

```bash
dotnet test tests/AmericasLauncher.Mac.Tests
```

More in [src/AmericasLauncher.Mac/README.md](src/AmericasLauncher.Mac/README.md).

## How the code is organized

| Folder | What |
|---|---|
| `src/AmericasLauncher.Mac` | The macOS app (Avalonia): windows, pages, styles |
| `src/AmericasLauncher` | The original Windows app (WPF). Its `Services/` and `Models/` are shared with the Mac app; the folder is kept unchanged so updates from the original project merge cleanly |
| `src/AmericasLauncher.Mac/Mac` | Mac runner support: runner list, Mac checks, installer, launcher, Port Status data |
| `data/mac-status.json` | Port Status' own notes ("What changed") and its runner list when MetalWatch-VI cannot be reached |
| `tests/AmericasLauncher.Mac.Tests` | Tests for the Mac app (headless, no network; a fake runner stands in for the real one) |
| `release-notes` | The Mac version's release notes, shown on the Release Notes page |

## Credits

Americas Launcher was created by [isaac-btw](https://github.com/isaac-btw/AmericasLauncher). This fork only adds
the macOS version. Port Status uses [MetalWatch-VI](https://metalwatch-vi.github.io/); VIctory Halfwave is by halfwave50; BareMetalVI is by the [BareMetalVI](https://github.com/BareMetalVI) project; MacBox GDK is by [0xjohnnydev](https://github.com/0xjohnnydev/macbox-gdk), WinMac is by [sahib453](https://github.com/sahib453/WinMac), its 16 GB fork by [Dhwaj1108](https://github.com/Dhwaj1108/WinMac-16GB), Palmera is by [maxritter](https://github.com/maxritter/palmera), and the MacBox GDK srt fork is by [srt54558](https://github.com/srt54558/macbox-gdk).

## Support development

The launcher is free and will stay free. If it helps you, you can support the Mac version's development:

[![Donate on Donatello](https://img.shields.io/badge/Donate-Donatello-F59E0B?style=for-the-badge&logo=buymeacoffee&logoColor=white)](https://donatello.to/JzM1ckey)

## License

[GNU GPL v3](LICENSE) (`GPL-3.0-only`), the same as the original project, which moved from GPL v2 to GPL v3 in its v2.1.

## Disclaimer

Americas Launcher is an independent open-source project and has **no affiliation, association, authorization,
endorsement, or connection whatsoever with Grand Theft Auto (GTA), Rockstar Games, or Take-Two Interactive**. It is
also not affiliated with the developers of XCL, VIctory, Portwatch VI, MetalWatch-VI or the Mac runners listed above — those
projects are developed separately under their own licenses. Use of pirated or leaked content is not supported.
