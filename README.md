# Jarvis — Warehouse Assistant

Jarvis combines a Unity warehouse app with an OMS website and a Node.js service. The app provides warehouse tasks, barcode/QR lookup, inventory, AR navigation and an AI assistant that can be opened during AR.

**Current Unity source: 0.4.14 · Unity 6000.4.7f1 · Android ARM64**

## Open the app on a laptop

1. Clone or download this repository.
2. In Unity Hub, add [unity/JarVis-Warehouse-AR](unity/JarVis-Warehouse-AR).
3. Install Unity **6000.4.7f1**. Android Build Support is needed only for an Android build.
4. Open `Assets/Scenes/JarVisFigmaApp.unity` and press **Play**.

The app opens Home in English. Home includes presence, activity streak, quick actions and **Today's tasks**. The **User guide** is at the bottom, after Today's tasks, with English/Vietnamese instructions, six QR codes and a downloadable QR PDF.

- [English / Vietnamese user guide](unity/JarVis-Warehouse-AR/Docs/USER_GUIDE_VI_EN.md)
- [Unity project and features](unity/JarVis-Warehouse-AR/README.md)
- [Development guide](unity/JarVis-Warehouse-AR/CONTRIBUTING.md)
- [Latest Editor review results](unity/JarVis-Warehouse-AR/Docs/USER_GUIDE_REVIEW_0414.txt)

## Review account and QR codes

The guide displays **Account: admin · Password: 123456**. Choose **Open sign in** in the guide, or **Profile → Connect employee account**. Online sign in and AI require a reachable, configured OMS service with that account; opening the Unity project does not provision it.

The six codes are **Milk, A1, A2, A, B and C**. Display them on a second screen or print them for camera scanning. Mission #00001 delivers A1 to B and A2 to C. Each of the three catalogue products has quantity 1; milk is at B, while the notebooks' locations update after mission completion.

## Features

- Task list, progress, delivery confirmation and mission reset.
- Barcode/QR scanning, product details and inventory lookup.
- Room map and AR guidance using the registered room alignment.
- Jarvis chat, photos and voice, including assistance during AR.
- Inbound/outbound screens, Excel export and issue reporting.
- English/Vietnamese interface, theme and text-size settings.

The bundled catalogue and room QR codes support review of the registered demonstration room. Live OMS data, online AI, device camera and physical AR depend on their configured services and supported hardware. Editor review verifies the interface and local flows; it does not certify live service availability or tracking accuracy in another room.

## Repository structure

| Folder | Contents |
| --- | --- |
| `unity/JarVis-Warehouse-AR` | Unity source, resources, project settings and in-app guide |
| `oms-web` | Manager OMS website |
| `oms` | OMS API, authentication and warehouse service modules |
| `static` | Browser assistant interface |
| `knowledge` | Reviewed assistant knowledge and SOP sources |
| `docs`, `scripts`, `tests` | Backend documentation, maintenance tools and checks |

For the Node.js service, see [Backend setup](docs/BACKEND_SETUP.md) and [Runbook](docs/RUNBOOK_VI.md). Provider API keys belong in server environment variables, never in Unity assets or committed files.

## Android startup

The Unity splash screen and Unity logo are disabled in Player Settings and the Android configuration script. The first build scene is `JarVisFigmaApp`. This update contains source; no new APK is included.

## Tiếng Việt

Mở `unity/JarVis-Warehouse-AR` bằng Unity **6000.4.7f1**, mở scene `JarVisFigmaApp` rồi bấm Play. Ứng dụng mặc định tiếng Anh; có thể chuyển EN/VI. Hướng dẫn nằm cuối Trang chủ, dưới **Nhiệm vụ hôm nay**, gồm tài khoản kiểm tra, cách sử dụng và QR **Sữa, A1, A2, A, B, C**. Xem [hướng dẫn song ngữ](unity/JarVis-Warehouse-AR/Docs/USER_GUIDE_VI_EN.md).
