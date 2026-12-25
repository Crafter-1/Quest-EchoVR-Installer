# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

A 3D installer for Echo VR on Meta Quest headsets (not other Android devices), built in Unity 6000.3.18f1 with C#. It installs a signed Quest APK and its game data as named by the nevr-runtime release manifest. `README.md` has the full manifest, download and verification rules.

## Commands

```bash
# All tests (needs the .NET 10 SDK; no Unity required)
dotnet test Tests~/NevrManifest.Tests

# One test class or one test
dotnet test Tests~/NevrManifest.Tests --filter "FullyQualifiedName~NevrManifestPolicyTests"
dotnet test Tests~/NevrManifest.Tests --filter "FullyQualifiedName~NevrGameDataWiringTests.OnlyTheZipTheManifestNamesIsExtracted"
```

The APK is built from the Unity Editor (Android target). There is no command-line build script or linter. `Assets/Editor/MetaAarNamespacePatcher.cs` runs before each Android build to fix duplicate namespaces in Meta's AARs.

## Testing boundary

- The test project compiles `Assets/Scripts/NevrManifest/*.cs` and `QuestUpdateManifest.cs` directly. Keep those free of `UnityEngine` and within C# 9.
- MonoBehaviours can't run under `dotnet test`. The `*WiringTests` instead assert on their source text (names and ordering), so refactoring `Download.cs` and similar files can break them.
- Android calls are behind `UNITY_ANDROID && !UNITY_EDITOR`, so the editor does not exercise real package queries or installs.

## Architecture

`Assets/Scripts/` has three layers: `NevrManifest/` (pure trust and download rules), `NevrInstall/` (Unity and Android adapters: manifest fetch, HTTP download, package queries) and the top-level MonoBehaviours (UI and flow).

Flow:

1. `StoragePermissionGate` waits for storage access, then routes: a non-nevr Echo VR (stock or another signer) must be uninstalled first; an existing install goes to `AfterInstallController`; otherwise `InstallMenuController` shows the main menu.
2. `NevrReleaseManager.Refresh` fetches and verifies the manifest (`NevrManifestClient`) and picks the APK and game data for the channel (`beta`).
3. `NevrQuestRelease.Plan` compares that APK with the installed package.
4. `ApkInstaller` downloads, verifies and installs the APK. `Download` fetches, verifies and extracts the game data.
5. `InstallVersionMarker` / `QuestUpdateManager` record the install as pending, then final once the data is set up.

`NevrInstallGate` is a static flag that holds back `Download` until a manifest has been accepted. Both `InstallMenuController` and `AfterInstallController` (update check, missing-data recovery) open it; any new entry into the data flow must go through a manifest refresh first.

Moving from another signer's APK ("migration", in `AfterInstallController`) downloads the game data first, then uninstalls and installs.

## Security rules to preserve

- The minisign signature is checked against the pinned keys before the JSON is parsed.
- Nothing unsigned is downloaded, there is no fallback server or file name, and redirects are not followed.
- Game data is written as `.part` and renamed only after its size and SHA-256 match.
- The APK is re-checked just before the install intent, and the installed signer is checked afterwards.

## Releases and PRs

- Raise `NevrPinnedKeys.MinManifestVersion` for every installer release.
- UI references and button handlers are wired in `Assets/Scenes/SampleScene.unity`, and C# diffs don't show that. Some "retired" fields exist only to keep scene references valid.
- The PR template asks for headset testing (model and Horizon OS version) and any editor wiring needed.
