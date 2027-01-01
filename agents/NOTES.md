# Shared notes

Things that cost an agent time, so the next one doesn't pay again. One bullet each, newest last in its section. Delete a note once it stops being true.

## Building

- .NET 10 lives in `~/.dotnet10`, apart from the `~/.dotnet` other projects use. Distro packages can be too old for the repo's analyzers.
- The web client needs Node 24 or newer (`~/.local/node24`). With an older Node, `npm ci` fails and leaves no `dist`.
- First app build takes about 3 minutes, the server about 1.
- Baseline on 16 Dec 2026: every server test passes, and so do the app's unit tests, detekt and lint.
- On the Alienware, two `ParseNetworkTests` cases fail on unchanged `master` because `localhost` resolves only to `::1` there. Not a regression.

## Running

- `server start` waits for the API. The web page answers 503 for a few more seconds.
- Users created through the API are hidden, so the TV's picker shows "We couldn't find any accounts" until `IsHidden` is false. `seed-server` sets it.
- A library added through the API needs a separate `/Library/Refresh` before films appear.
- Signing in again with the same `DeviceId` revokes the token that device had before. Tests that sign one user in twice need two device ids.
- Calls need `Authorization: MediaBrowser Token="…"`.
- The emulator doesn't discover the server on its own. Type the address.
- `tv key 5` sends key code 5, which is Call. For digits use `tv key KEYCODE_5`.
- To see the app's screensaver, pick it with `adb shell settings put secure screensaver_components <app id>/org.jellyfin.androidtv.integration.dream.LibraryDreamService`, set `stay_on_while_plugged_in` (global) to 0 and `screen_off_timeout` (system) to 10000, then wait. It skips films rated above 13 by default.
- `InteractionTrackerViewModel` is one shared instance, but its `viewModelScope` ends with the first activity. Anything started in that scope stops working after a profile switch.
- The debug app has its own id (`org.jellyfin.androidtv.debug`), so it installs beside the store version without touching it.

## Updating our TV app

- `home/shield` is the build on the Shield: the profile lock, themes and logo on top of an official release. Merge a feature branch into it to ship it there.
- On the Alienware, cron runs `tv-update check` once a day. For a new stable release it merges the tag, builds, tests, pushes `update/<tag>` and opens a pull request into `home/shield`. It never installs.
- Cron runs a copy in `~/.local/lib/jellyfin-tv-update`. After changing `tv-update` or `env.sh`, copy both there.
- On a clash it stops. Merge the tag by hand on a branch called `update/<tag>`, push it, and the next check builds from that.
- `tv-update status` gives the last result. The built app and logs are in `~/.local/state/jellyfin-tv-update`, and the TV's address is in `~/.config/jellyfin/tv-update.env`.
- Until the owner merges an update into `home/shield`, the next release starts from the older version and can hit the same clash again.

## Going upstream

- Two PIN pull requests were closed: [#5352](https://github.com/jellyfin/jellyfin-androidtv/pull/5352) for being AI-written, and [#5518](https://github.com/jellyfin/jellyfin-androidtv/pull/5518). On the second, a maintainer said there were no plans for it in the app and that PINs would have to be configurable on the server.
- The request itself is still open: [#3509](https://github.com/jellyfin/jellyfin-androidtv/issues/3509).
- [Jellyfin's AI policy](https://jellyfin.org/docs/general/contributing/llm-policies/) bans AI-written pull request text and comments, and wants small commits that the author can explain. Agents don't post upstream. The owner does, in their own words.
- The same maintainer closes large AI-written pull requests, but has merged small ones that say plainly how AI was used and were tested by the author.
- What reviewers ask for: new strings only in `values/strings.xml`, with no `lbl_` or `pref_` prefix; a `focusKey` on every settings item; `Duration` rather than milliseconds; Compose for new screens; constructor injection; one subject per pull request; few comments.
- The fork's `profile-lock` branch is the version for upstream. `fix-screensaver-timer` holds a separate bug fix: the in-app screensaver doesn't start after switching user.
- In fork pull requests and commits, never write `jellyfin/<repo>#123` or a link to an upstream issue or pull request. GitHub adds "mentioned this" to the upstream page, and editing it out afterwards does not remove it. Name them in plain words instead. This happened once, on 16 Dec 2026 (server fork PR 2).
- `gh pr edit` fails on these repos with a Projects (classic) error. Use `gh api -X PATCH repos/<owner>/<repo>/pulls/<n> -F body=@file`.
- Since 11 Dec 2026, upstream `RequestHelpers.AssertCanUpdateUser` lets only administrators update a user, so on `master` a non-admin can't change their own password through the API.

## Decisions

- 16 Dec 2026: no Claude cloud sessions. Hex Power runs things, Alienware does the rest.
- 16 Dec 2026: prefer keeping the PIN on the TV, with no server change. Username and password stay as the full sign-in.
- 16 Dec 2026: the app is forked and the lock is built in [jellyfin-androidtv#1](https://github.com/thomasmillercf/jellyfin-androidtv/pull/1). Kids open their profile with no code. The idle time is a setting, 5 minutes by default.
- 16 Dec 2026: a server-side PIN is built as a second option, to show upstream beside the TV-only one: [jellyfin#2](https://github.com/thomasmillercf/jellyfin/pull/2) (server) and [jellyfin-androidtv#2](https://github.com/thomasmillercf/jellyfin-androidtv/pull/2) (app, stacked on the lock). The owner prefers the TV-only PIN but wants whichever upstream will merge.

