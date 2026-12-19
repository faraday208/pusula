**English** · [Türkçe](README.tr.md)

# pusula

[![CI](https://github.com/faraday208/pusula/actions/workflows/ci.yml/badge.svg)](https://github.com/faraday208/pusula/actions/workflows/ci.yml)

![A short tour with the demo in samples/: the overview of a Claude Code configuration, a broken link opened at its line, the quick opener, then a note of an Obsidian vault with its backlinks](docs/screenshots/demo-en.gif)

**Read your AI agent configuration and your Markdown vaults in the browser.** pusula is a small local server that
shows a folder such as `~/.claude`, an Obsidian vault or any folder of Markdown files as a readable, linked site:
which file links to which, what is broken, and — for Claude Code — what every session loads and what it costs.

It runs on your own computer and only reads. Nothing about your files or folders leaves your machine; the one request it makes is the check for a newer release, which you can [turn off](#updating).

![The overview of a Claude Code configuration: tokens loaded in every session, layers, broken and orphan links](docs/screenshots/overview-en.webp)

## What you get

- **File tree and rendered Markdown** with wikilinks, callouts, task lists, tags and embedded notes.
- **Links and backlinks** for every file, with the line each link is on.
- **For `~/.claude`:** when each file is loaded (every session, when a matching file is read, on demand, only when
  you invoke it) and roughly how many tokens it adds — so you can see why every session starts heavy.
  Memory notes are linked by the `name` in their frontmatter.
- **Health checks:** broken links, orphan files, links to memories or notes that are not written yet, frontmatter
  errors with the line they are on.
- **What changed:** the overview compares the folder with how it was yesterday and a week ago: the tokens of every
  session, the files that were added, removed, grew or shrank, and the links that broke or were fixed.
- **For Obsidian vaults:** wikilinks resolved the way Obsidian does, tags, the entry note, recently changed and most
  linked notes.
- **Live:** pages update while Claude (or you) edit the files.
- **Several folders:** keep a list of sources and switch between them; add one from the browser with a folder picker.
- Two languages (English, Turkish), keyboard friendly, works on a tablet or phone.

![A vault note with its tags, properties, backlinks and outgoing links](docs/screenshots/note-en.webp)

## Quick start

### Download and run

Take the file for your computer from the [latest release](https://github.com/faraday208/pusula/releases/latest):
Windows (x64), Linux (x64, or ARM64 such as a Raspberry Pi) or a Mac with Apple silicon. It is one file with .NET
inside; there is nothing to install.

```bash
mv pusula-*-linux-x64 pusula && chmod +x pusula   # on a Mac the file ends in osx-arm64
./pusula ~/.claude                               # your Claude Code configuration
./pusula                                         # or your list of sources
```

On Windows double-click `pusula-…-win-x64.exe`, or run it in a terminal with the same arguments. pusula opens
<http://localhost:5190> in your browser; closing its window (or Ctrl+C) stops it. Started again while it runs, it opens
the one that runs, but only if it proves to be a pusula of yours (see *Privacy and safety*); otherwise, with `--urls`, it stops with
"port in use". If port 5190 is taken, pusula uses a free port instead and says so; a second double click still finds
the one that runs, if that was itself started by a double click (or without folders on the command line); otherwise a new one starts. On Windows the window stays open after an error, until you press Enter, so you can read it. With
`--urls` the port you chose is never changed. `--no-browser` leaves the browser closed; over SSH, or on Linux without
a desktop, it stays closed anyway. Each release lists the SHA-256 of its files in `SHA256SUMS.txt`.

The files are not signed yet, so the first start needs one more step:

- **macOS** says it cannot check the file: allow it in System Settings → Privacy & Security (**Open Anyway**), or run
  `xattr -d com.apple.quarantine pusula` once.
- **Windows** SmartScreen says it protected your PC: **More info** → **Run anyway**. With Smart App Control on,
  Windows runs no unsigned program at all; the Linux file under WSL works there.
- **Linux** needs ICU (`libicu`), which most systems have. Without it pusula says so; install it, or start pusula with
  `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1` (folder names in the folder picker are then sorted by code point).

### From source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/faraday208/pusula.git
cd pusula
dotnet run --project src/Pusula -- "$PWD/samples/claude" "$PWD/samples/vault"   # try it on the synthetic demo
dotnet run --project src/Pusula -- ~/.claude                                     # your own configuration
```

Open <http://localhost:5190>. Give folders as absolute paths or starting with `~`: `dotnet run` starts the server in
`src/Pusula`, so a relative path would be looked up there. `"$PWD/…"` works in bash, zsh and PowerShell.

The examples below use `pusula`; from source, write `dotnet run --project src/Pusula --` in its place.

## Sources

With no folders on the command line, pusula reads its list of sources from `sources.json` in your user
configuration folder (`~/.config/pusula/` on Linux, `%APPDATA%\pusula\` on Windows; the **Sources** page shows the
exact path). Without that file it shows `~/.claude`; if there is no `~/.claude` either, the list starts empty and you
add folders on the **Sources** page.

```json
{
  "sources": [
    { "name": "~/.claude", "path": "~/.claude" },
    { "name": "Notes", "path": "~/Documents/notes" }
  ]
}
```

On Windows, write a path with forward slashes (`C:/Users/you/notes`) or doubled backslashes (`C:\\Users\\you\\notes`): the file is
JSON, where a single backslash starts an escape.

- **Add or remove** sources on the Sources page: **Choose folder…** lists the Obsidian vaults it finds on the disk and
  the folders of linked notes it recognizes by their content (an entry note such as `README.md` or `Home.md`, mostly
  Markdown files, wikilinks between the notes), and lets you browse folders. Changes are written to `sources.json`;
  editing the file by hand works too, without a restart.
- **Profiles** are detected automatically: a folder with `.obsidian/` is an Obsidian vault, a Claude Code
  configuration folder is shown with load layers and tokens, anything else as plain Markdown. A Claude Code folder is
  labelled **global** when it is `~/.claude` and **project** when it is the `.claude` folder of a project.
- **Folders on the command line** (`pusula <folder> [<folder>…]`, before any option such as `--urls`) replace the list.

## Remote access

pusula reads the folders of the computer it runs on; another device is just a screen. **pusula has no login**: anyone
who can reach its address can read the files it shows. By default it listens on `localhost` only.

| Way | How | |
|---|---|---|
| Private network ([Tailscale](https://tailscale.com) or similar) | `pusula --urls http://<tailscale-ip>:5190` | ✅ recommended: encrypted, only your devices |
| SSH tunnel | `ssh -L 5190:localhost:5190 <user>@<computer>`, then open <http://localhost:5190> | ✅ |
| Home network (LAN address) | `--urls http://<lan-ip>:5190` | ⚠️ only on a network you trust: plain HTTP |
| The internet (port forwarding, public tunnels) | | ❌ don't |

Adding or removing sources and browsing folders work only from the computer pusula runs on. To allow them from your
private network too, start it with `--Pusula:AllowRemoteEdit true`. Other websites can never change your sources or
browse your folders, whatever the setting, and the server answers only to IP addresses, `localhost`, its own machine name and `*.ts.net`; add other names with
`--Pusula:AllowedHosts "name1;name2"`.

## Privacy and safety

- **Read-only.** pusula never writes to the folders it shows. It writes only files of its own: `sources.json`, and for
  **What changed** one small summary of a folder a day (the tokens of each file and the broken links; about 30 KB for
  300 files), taken the first time its overview is opened that day. The summaries are in `~/.local/state/pusula/` on
  Linux and macOS (`$XDG_STATE_HOME/pusula/` when that is set) and in `%LOCALAPPDATA%\pusula\` on Windows; a week of them
  is kept, and deleting the folder forgets them. The same folder holds `instance-key`, a random key that only you can read,
  made by a pusula that opens the browser: a second pusula uses it to check that what holds the port is a pusula of
  yours before it opens that page. Next to it, `instance-address` holds the address that pusula opened (a loopback address, removed when that pusula stops; only a pusula started without folders on the command line records it), so that a second one finds it even on another port; it is never opened without the key's proof.
- **Only `.md` files are indexed and served**; `settings.json`, credentials and other files never leave the server.
- **Recognizing note folders reads a little of your notes.** To tell a folder of notes that has no `.obsidian/` folder,
  **Choose folder…** reads the first few kilobytes of some of its notes (at most 20 per folder) and only looks for a
  wikilink. This happens on this computer only; nothing of what it reads is kept or sent anywhere.
- **Links to network locations are never followed.** A symbolic link that leads to a network path (a `\\server\share`
  path on Windows) is skipped and never opened, so a folder that someone else made cannot make pusula contact a server.
- **Local-first.** No accounts, no telemetry, and pusula needs no network to work. The one request it makes is the check
  for a newer release, which you can turn off (see [Updating](#updating)). The JavaScript libraries are in the repository.

## Limits

- Token counts are a rough estimate (characters ÷ 4).
- Images, Mermaid diagrams, Obsidian Bases, canvases and footnotes are not drawn yet; raw HTML is shown as text.
- The downloads are not signed yet: macOS and Windows ask once before the first start (see [Quick start](#quick-start)).

## Updating

pusula uses [semantic versioning](https://semver.org). Every release gets a tag (`v0.1.0`), an entry in
[CHANGELOG.md](CHANGELOG.md) and a page under [Releases](https://github.com/faraday208/pusula/releases).

- **To hear about new releases:** on GitHub choose **Watch → Custom → Releases**.
- **To update:** download the new file (or `git pull` the source), then start pusula again.
- **Which version am I running?** It is shown at the bottom of the Sources page, and `pusula --version` prints it.

**The check for a newer release.** When the downloaded pusula starts, and then once a day while it runs, it asks GitHub
(`api.github.com`) for its latest release and shows a notice when a newer one is out: a link in the top bar, a line at
the bottom of the Sources page and one line in the terminal. That request is the only one pusula makes, and nothing is
downloaded or installed. Nothing about your files or folders is sent; GitHub sees your IP address and the pusula
version (in the `User-Agent`, such as `pusula/0.3.0`). To turn it off, start pusula with `--Pusula:CheckForUpdates false`.
It is also off in `dotnet run`, unless you start it with `--Pusula:CheckForUpdates true`.

## Development

```bash
dotnet build pusula.slnx
dotnet test --solution pusula.slnx                                                  # .NET tests
node --disable-warning=MODULE_TYPELESS_PACKAGE_JSON --test "tests/web/*.test.mjs"   # UI tests
```

- `src/Pusula`: one ASP.NET Core project (minimal APIs) — the server indexes the folders and answers JSON; the UI in
  `src/Pusula/wwwroot` is plain HTML, CSS and JavaScript with no build step. API description: `/openapi/v1.json`.
- Tests use synthetic data only. `CLAUDE.md` holds the rules for contributors and their AI agents.

## Contributing

pusula is a small, selective project: every feature rests on a real use. Bug reports, fixes and ideas are welcome.
Send a small fix straight away; for anything bigger, please open an issue first, so we can agree on it before you
spend time on it.

- [CONTRIBUTING.md](CONTRIBUTING.md): how to build, test and send a change
- [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md): how we treat each other
- [SECURITY.md](SECURITY.md): how to report a vulnerability privately, not in an issue

## License

[Apache-2.0](LICENSE)
