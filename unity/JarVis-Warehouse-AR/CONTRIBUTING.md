# Development guide

## Project entry and structure

Use Unity **6000.4.7f1** and `Assets/Scenes/JarVisFigmaApp.unity`. The runtime UI uses uGUI and TextMeshPro with a 412 × 915 logical portrait viewport. Keep Unity assets together with their `.meta` files and retain referenced legacy scenes until their dependencies have been checked.

| Area | Main modules |
| --- | --- |
| Navigation and session | `ImportedFigmaNavigation`, `OmsMobileSession`, `OmsMobileApi` |
| Home and activity | `ImportedHomeDashboard`, `ImportedPresence`, `PrototypeMascot` |
| User guide and QR library | `JarvisUserGuide` |
| Inventory and catalogue | `ImportedWarehouseLists`, `JarvisLocalCatalogue` |
| Scanner | `ImportedCameraScanner`, `ScannerCameraLease` |
| Chat and media | `ImportedJarvisChat`, `ImportedChatMedia`, voice recording/playback components |
| Task and room AR | Mission controllers, registered room assets and tracking components |
| Export | `WarehouseExcelExport` |
| Language and appearance | `ImportedAppLocalization`, `ImportedSettings`, `Tools/imported-translations.tsv` |

## Editing

Inspect the relevant module and current changes before editing. Runtime C# repairs normally do not require rebuilding imported scenes. Preserve route IDs, product identifiers, registered coordinates and existing data contracts. Keep shared layout, localization and theme handling in their existing modules.

Use the localization source table for interface text. Product identifiers, user messages and server content are data and must not be translated as UI labels. Do not replace functional chat prompts or test utterances when editing developer documentation.

## Local services

Configure the existing OMS service locally; endpoint configuration may be held in ignored `Library/JarvisBackend.local.json`. The repository root contains the backend source. Use an explicitly chosen database and environment configuration, and keep credentials, provider keys and database files outside source control.

Editor tests use isolated fixtures where supported. A fixture passing does not prove an authenticated live service, phone camera or physical room alignment. Do not seed operational inventory as part of UI verification.

## Focused verification

- `ProjectBootstrap.JarvisExperience0414Review`: Home, user guide, sign-in navigation, QR payloads, localization and layout. Results are recorded in `Docs/USER_GUIDE_REVIEW_0414.txt`.
- Translation checks: `node Tools/audit-imported-localization.cjs`.
- Backend checks: `npm run verify` and `npm run validate:knowledge` from the repository root.
- Run the relevant module's Editor review when its behavior changes. Keep unsaved work safe and avoid launching a second Editor against an already-open project.

For Android builds, confirm the first enabled scene is `JarVisFigmaApp`, the product identity is Jarvis and both Unity splash flags remain disabled. Report Editor, device, live API and physical AR checks separately.
