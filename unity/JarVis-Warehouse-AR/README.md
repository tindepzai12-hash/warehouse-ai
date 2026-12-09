# Jarvis — Unity Warehouse App

Version **0.4.14**, Android version code **38**, Unity **6000.4.7f1**.

## Quick start

1. Add this folder to Unity Hub and open it with the version above.
2. Open `Assets/Scenes/JarVisFigmaApp.unity`.
3. Press Play. The app opens Home in English.
4. Scroll below **Today's tasks** to **User guide** for English/Vietnamese instructions, the review account, six QR codes and the bundled QR PDF.

Read the [bilingual user guide](Docs/USER_GUIDE_VI_EN.md) for the complete review flow. Online authentication and Jarvis AI need the configured OMS service. Android Build Support is required for APK export; a new APK is not included in this source update.

## Features

- Home with presence, activity streak, quick actions, Today's tasks and user guide.
- Assigned, Working and Completed tasks; mission delivery and reset.
- Barcode/QR scanner, compact inventory and product details.
- Room map and AR delivery routes for the registered room.
- Jarvis text, image and voice assistance, accessible while using AR.
- Inbound/outbound screens, Excel export and issue reporting.
- English/Vietnamese UI, theme and text-size controls.

The local catalogue contains Milk, A1 and A2, quantity 1 each. Mission #00001 delivers A1 to B and A2 to C. Milk defaults to B; notebook locations update after completing the mission. Location QR codes A/B/C use the registered room coordinate system.

## Startup and Android configuration

- Main scene: `Assets/Scenes/JarVisFigmaApp.unity`, first in Build Settings.
- The Unity startup splash and Unity logo are disabled.
- Product name: **Jarvis**; application ID: `com.teep.jarviswarehousear`.
- Android ARM64 / IL2CPP, minimum API 29, OpenGL ES 3, portrait orientation.
- AR Foundation / ARCore provide the Android AR integration.

`Assets/Editor/ProjectBootstrap/AndroidProjectConfigurator.cs` applies these settings. Build entry point: `ProjectBootstrap.AndroidBuild.BuildApk`. Configure Android Build Support and local signing settings before building. Existing legacy scenes and their dependencies are retained for compatibility; they are not the main startup flow.

## Development and verification

See [CONTRIBUTING.md](CONTRIBUTING.md) for module responsibilities, local configuration and focused checks. The [0.4.14 review results](Docs/USER_GUIDE_REVIEW_0414.txt) cover the guide, Home, sign-in navigation, QR decoding and layout in English/Vietnamese, light/dark themes and multiple text sizes. They do not establish physical AR accuracy or live account/AI availability.

Backend source is at the [repository root](../../README.md). Provider secrets remain server-side. Generated Unity caches, local credentials, databases, APKs and build outputs are excluded from this source package.
