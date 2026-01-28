# Stream Deck Countdown Timer

A powerful countdown timer plugin for Elgato Stream Deck with support for durations up to 48 hours, customizable layouts, sound alerts, and intuitive dial controls.

## Features

- ⏱️ **Extended Duration Support** - Set countdown timers up to 48 hours
- 🎚️ **Dial Controls** - Use Stream Deck dial to adjust time with rotation
- 🎨 **Multiple Layouts** - Choose from various visual themes (Default, Dark, Light, Blue)
- 🔔 **Sound Alerts** - Configurable audio alerts when timer completes
- ⚡ **Quick Actions** - Start/stop with dial press, reset with touch
- 🎯 **Precision Control** - Adjust time in 10-second increments

## Project Structure

```
streamdeck-countdown-timer/
├── src/
│   ├── Plugin/
│   │   └── StreamDeckCountdownTimer.Plugin/
│   │       ├── Actions/           # Action handlers for Stream Deck events
│   │       │   └── CountdownAction.cs
│   │       ├── Services/          # Business logic services
│   │       │   ├── TimerService.cs
│   │       │   ├── SoundService.cs
│   │       │   └── LayoutService.cs
│   │       ├── Models/            # Data models and configurations
│   │       │   ├── TimerSettings.cs
│   │       │   └── LayoutConfig.cs
│   │       ├── Communication/     # WebSocket handling for SDK
│   │       │   └── WebSocketHandler.cs
│   │       └── manifest.json      # Stream Deck plugin manifest
│   │
│   └── Assets/
│       ├── Icons/                 # Plugin icons
│       ├── Sounds/                # Alert sound files
│       └── Layouts/               # Layout templates
│
├── tests/
│   └── StreamDeckCountdownTimer.Tests/  # xUnit test project
│       ├── TimerServiceTests.cs
│       ├── SoundServiceTests.cs
│       └── LayoutServiceTests.cs
│
├── StreamDeckCountdownTimer.sln   # .NET solution file
└── README.md
```

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later
- [Elgato Stream Deck Software](https://www.elgato.com/en/downloads)
- Visual Studio 2022 / VS Code / Rider (recommended)

### Development Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/aatmmr/streamdeck-countdown-timer.git
   cd streamdeck-countdown-timer
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run tests**
   ```bash
   dotnet test
   ```

### Project Configuration

The plugin is configured via `manifest.json` which defines:
- Plugin metadata (name, author, version)
- Stream Deck actions and their properties
- Supported controllers (Encoder/Dial)
- UI layouts and icons

### Building the Plugin

To create a distributable plugin package:

```bash
dotnet publish src/Plugin/StreamDeckCountdownTimer.Plugin/StreamDeckCountdownTimer.Plugin.csproj -c Release
```

The compiled plugin will be in `src/Plugin/StreamDeckCountdownTimer.Plugin/bin/Release/net8.0/publish/`

## Development Guide

### Core Components

#### TimerService
Manages countdown timer logic with precision timing, duration validation, and event notifications.

#### SoundService
Handles audio alert playback when timer completes.

#### LayoutService
Manages visual themes and layout configurations for the Stream Deck display.

#### CountdownAction
Main action handler that processes Stream Deck events (dial rotation, press, touch) and coordinates between services.

#### WebSocketHandler
Manages bidirectional communication with the Stream Deck SDK via WebSocket protocol.

### Testing

The project uses xUnit for unit testing. Tests are located in the `tests/` directory and cover:
- Timer service functionality
- Sound service operations
- Layout service management

Run all tests:
```bash
dotnet test
```

Run specific test class:
```bash
dotnet test --filter "FullyQualifiedName~TimerServiceTests"
```

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author

**Maik Müller (aatmmr)**

## Acknowledgments

- Elgato for the Stream Deck SDK
- The .NET community for excellent tooling and libraries
