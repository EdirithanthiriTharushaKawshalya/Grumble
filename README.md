# Sidekick

Sidekick is a native Windows desktop companion. Mira walks along the taskbar and occasionally thinks aloud as she goes about her day. Settings are available from the Sidekick icon in the Windows notification area.

## Install

Run the installer in [desktop](desktop). For an upgrade, quit the running Sidekick or Grumble session first, then select **Update** or **Upgrade** in Setup. Sidekick keeps settings and companion memories in the current Windows user's local app data.

## Build

Run the following in Windows PowerShell on a PC with .NET Framework:

    .\source\build-desktop.ps1

The build produces a versioned per-user installer in desktop. No package restore is required.

## Project layout

- source/App contains the desktop overlay, companion behavior, and settings windows.
- source/Assets contains the sprite sheets and visual identity.
- source/Installer contains per-user installation, updates, and migration from Grumble.
- desktop contains the current installer.
