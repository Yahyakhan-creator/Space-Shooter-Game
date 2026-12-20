# Last Relay

Restore a communications relay by clearing the selected patrol.

## Run on Windows

Open LastRelay.csproj in Visual Studio with the .NET desktop development workload and .NET Framework 4.8 targeting pack. Restore NuGet packages (EZInput 1.3.2), then press F5. Start opens the displayed difficulty (initially Easy). Difficulty changes it for this session. Controls shows the keys. Enter returns home after a result, arrows steer, Space fires, and M toggles sound.

## Independent difficulties

- Easy: 3 drones, patrol speed 2, one enemy shot every 50 ticks.
- Medium: 4 drones, speed 3, one enemy shot every 35 ticks.
- Hard: 5 drones, speed 4, one enemy shot every 20 ticks.

## Design and review

See Project-report.pdf for the algorithm, code walkthrough, trade-offs, UML, and test checklist. Game.cs contains the original game logic. Artwork comes from the supplied Helping Assests.zip. This project shares its teaching approach with its companion project. Design references: [Haniya](https://github.com/haniya-batool5/Space-Shooter-Game) and [Nasim](https://github.com/nasimrafiq/shooter-gsme-).
