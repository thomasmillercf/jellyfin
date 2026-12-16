# Android TV app: sign-in and session map

Paths are under `androidtv/app/src/main/java/org/jellyfin/androidtv/`. Checked on `release-0.20.z`, 16 Dec 2026.

| Piece | File |
| --- | --- |
| Profile picker ("Who's watching?") | `ui/startup/fragment/ServerFragment.kt` |
| Password form, opens the system keyboard | `ui/startup/fragment/UserLoginCredentialsFragment.kt` |
| Entry activity, chooses picker or home | `ui/startup/StartupActivity.kt` |
| Everything after sign-in | `ui/browsing/MainActivity.kt` |
| Start, switch, restore and destroy a session | `auth/repository/SessionRepository.kt` |
| Password, saved token and Quick Connect sign-in | `auth/repository/AuthenticationRepository.kt` |
| Saved users and tokens (`authentication_store.json`) | `auth/store/AuthenticationStore.kt` |
| Auto sign-in and "always authenticate" settings | `auth/store/AuthenticationPreferences.kt` |
| Idle timer, drives the in-app screensaver | `ui/InteractionTrackerViewModel.kt` |
| Per-user settings screen | `ui/settings/screen/authentication/SettingsAuthenticationServerUserScreen.kt` |

## How it behaves without the profile lock

- After one password sign-in the token is saved. Picking that profile again never asks for anything.
- Auto sign-in defaults to the last user, so a restart goes straight back into Adults. Seen on the emulator.
- "Always authenticate" applies to every profile, so it would put the password form in front of Kids too.
- `MainActivity.onStop` only ends the session when auto sign-in is off or "always authenticate" is on.

## Ways into a profile that a lock has to cover

| Way in | Where |
| --- | --- |
| Pick the profile | `AuthenticationRepository.authenticateAutomatic` |
| App start with auto sign-in | `SessionInitializer.kt` → `SessionRepository.restoreSession` |
| Returning from the Shield home screen or sleep | `MainActivity.onResume` |
| Home screen rows and links to an item | `StartupActivity` with `EXTRA_ITEM_ID`, or `ACTION_VIEW` |
| System search | `StartupActivity` with `ACTION_SEARCH`, `integration/MediaContentProvider.kt` |
| Settings opened from the picker | `ui/settings/screen/authentication/` |

`integration/LeanbackChannelWorker.kt` also publishes the signed-in user's titles to the Shield home screen, so adult titles and artwork can show there with the app closed.

The manifest sets `allowBackup="true"`, so anything secret a lock stores needs excluding from Android backups.
