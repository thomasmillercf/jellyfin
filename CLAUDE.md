# Jellyfin, for our living room

A personal fork that makes Jellyfin child-safe and easy to use on an NVIDIA Shield that the whole family shares. Getting it working well at home comes first. An upstream pull request is a maybe.

This file covers all three repos. `agents/scripts/setup` links it at `~/dev/jellyfin/CLAUDE.md`, so a session opened in any of them loads it.

| Folder in `~/dev/jellyfin` | What | Base branch |
| --- | --- | --- |
| `androidtv` | Kotlin app on the Shield. **Profile picker, sign-in, PIN and idle lock live here.** | `release-0.20.z` (upstream says never to base a fork on `master`) |
| `server` | C# server and API | `master` is 13.0 development. The home server runs 12.4, so base anything you deploy on tag `v12.4` |
| `web` | Web client, only built so the server has a UI | `master` |
| `data`, `media` | Throwaway test server state and films | not in git |

Read before you start: [`agents/NOTES.md`](agents/NOTES.md) for traps, [`agents/android-tv.md`](agents/android-tv.md) for where things are in the app.

## Build, run, test

Scripts are in `server/agents/scripts`. Run `source env.sh` first if you call `dotnet`, `node`, `adb` or `gradlew` yourself.

| Task | Command |
| --- | --- |
| Prepare a machine | `setup`, or `setup --tv` to add the emulator |
| Server | `server build`, `server web`, `server start`, `server stop`, `server logs` |
| Create test films and profiles (empty `data` only) | `media`, then `seed-server` |
| TV app | `tv build`, `tv start`, `tv install`, `tv open` |
| Drive the TV like a remote | `tv key DPAD_DOWN DPAD_CENTER`, `tv text 1234`, `tv shot /path/x.png` |
| Our TV app against official releases | `tv-update check` (runs daily on the Alienware), `tv-update status`, `tv-update install` only with the owner's go-ahead |
| App checks | `./gradlew testDebugUnitTest detekt lintDebug` |
| Server tests | `dotnet test Jellyfin.slnx` (about 4 minutes), or one project under `tests/` |

Test profiles: `Adults` (password `1234`) and `Kids` (no password, sees films up to age 7). From the emulator the server is `http://10.0.2.2:8096`.

A TV change is done when you have driven it on the emulator with remote keys and looked at the screenshot, as well as passing the checks.

## Working alongside other agents

1. **Look before you start.** Open draft pull requests are the list of claimed work: `gh pr list -R thomasmillercf/jellyfin` and `gh pr list -R thomasmillercf/jellyfin-androidtv`.
2. **One task, one branch, one worktree**: `git worktree add -b feat/<topic> ~/dev/jellyfin/wt/<topic> <base branch>`. The main clones stay on their base branch.
3. **Claim it** by pushing early and opening a draft pull request. Its description is the handoff: what works, what's left, how it was checked.
4. **Write down what you learned** in `agents/NOTES.md`, in the same pull request. Both machines get it through git. Claude's own memory is separate on each machine, so anything another agent needs goes here.
5. **Message a thread directly** only when one of you is blocked on the other.
6. **Never merge.** The owner reviews and merges.

Shared things on the Hex Power:

- Port 8096 is one test server for everyone. Don't wipe `data` while another branch is in use.
- Each agent takes its own emulator: `TV_SLOT=1 tv start`. Slot 0 is the default.

| Machine | Use it for |
| --- | --- |
| Hex Power | Running the server and emulators, builds, testing |
| Alienware | Builds, unit tests, research, code review |

Claude cloud sessions are not used for this project.

## Rules

- Never point tests at the home server or install on the Shield without the owner's go-ahead.
- This repo is public. No addresses, names, tokens or real passwords in files, commits or pull requests.
- Upstream branches start from `upstream/master` and must not contain `CLAUDE.md` or `agents/`. Read [Going upstream](agents/NOTES.md#going-upstream) first.
- Match the surrounding code. The app uses tabs, Koin for injection and `Timber` for logs.
