# Tidy Tabs 0.0.1

This diagnostic preview for RimWorld 1.7 reports the tabs exposed by the inspection pane for one selected humanlike pawn. The existing tab layout stays in place. The build runs on its own and detects Hospitality (Continued) when loaded.

## Try it in game

1. Extract the TidyTabs folder from the mod ZIP into RimWorld's Mods folder. Enable Tidy Tabs and restart RimWorld.
2. Load a map and select one colonist. Open the development log or Player.log and search for `[Tidy Tabs]`.
3. Check the profile and visible count against the inspection pane. Each row gives the visibility status, label key, full class name and assembly. The assembly identifies the code providing the tab. Several mods can share one assembly.
4. Repeat with a prisoner, a slave, a Hospitality guest and an outsider such as a trader or raider. A prisoner takes precedence over all other roles. Slaves take precedence over free colonists. Hospitality membership determines the Guests profile.
5. Compare the same pawn with RimHUD's modified inspection pane enabled and disabled. A tab that reports a visibility error should produce a warning with its type.

A new selection produces a report. While that pawn stays selected, the preview checks once per second and writes another report if the profile or tab details change. Selecting animals, buildings or multiple pawns skips reporting. Reports include pawn names and IDs.

## Build

Run `dotnet build TidyTabs/Source -c Release` from the repository root with the .NET 10 SDK. The project restores RimWorld 1.7.5041 reference assemblies from NuGet and writes TidyTabs.dll to TidyTabs/Assemblies. Package the About and Assemblies folders inside TidyTabs.
