# Changelog

All notable changes to pusula are listed here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.4.1] - 2026-12-19

A fix from a contributor, and new screenshots.

### Fixed

- A source whose root folder cannot be read now reports its permission error without starting a file watcher. Before, it
  showed as an empty source and its watcher kept restarting, writing several log lines a second. A folder named on the
  command line that cannot be read now stops pusula with one error line and exit code 1, as one that is too large does
  ("pusula: <folder>: The folder cannot be read (permission denied)."); a subfolder that cannot be read is still
  skipped (#2).

### Changed

- The README opens with a short animation, and its screenshots were taken again with this release and the demo in
  `samples/`.

## [0.4.0] - 2026-11-04

A double click on the downloaded file opens pusula in the browser, and pusula says when a newer release is out. The code
is that of 0.4.0-rc.2; this list is everything since 0.3.0.

### Added

- The downloaded file opens the page in the browser once it listens, so a double click on it is enough. `--no-browser`
  (or `--Pusula:OpenBrowser false`) leaves the browser closed. It stays closed over SSH and in `dotnet run` unless
  `--Pusula:OpenBrowser true` is given, and always on Linux without a desktop.
- Started again while it runs, pusula opens the pusula that runs instead of stopping with "address already in use", but
  only a pusula of the same user: it proves itself with a random key in pusula's state folder (`instance-key`, readable
  by that user only, made by a pusula that opens the browser). Anything else on the port keeps the "port in use" error.
- A pusula that opens the browser (without folders on the command line) records its address in `instance-address` in the
  state folder (same rules as `instance-key`; loopback addresses only). A second double click reads it and opens the
  running pusula, also when that one listens on another port, but only after it proves itself with the key. Only a
  pusula started without folders on the command line records and looks it up. The record is removed when that pusula
  stops, if it still holds its own address; a pusula that crashes leaves it, and the next start checks it.
- When port 5190 cannot be used (something holds it, such as a forward that left connections behind), pusula listens on
  a free port on `127.0.0.1` and says so in one line, instead of stopping with "address already in use". Only for the
  default address: a port given with `--urls` or the environment is never changed.
- A notice when a newer release is out: a link in the top bar, a line beside the version on the Sources page and one
  line in the terminal. The downloaded pusula asks GitHub (`api.github.com`) for its latest release when it starts and
  then once a day; that is the only request it makes. Nothing is downloaded and nothing about your files is sent.
  `--Pusula:CheckForUpdates false` turns it off; it is off in `dotnet run`. `GET /api/update` tells the state.
- On Windows, when pusula owns its console window (a double click), an error waits for Enter ("Press Enter to close
  this window.") instead of closing the window at once; an exception that nothing handles does the same.

## [0.4.0-rc.2] - 2026-11-03

The second pre-release: a double click now opens pusula even when port 5190 is taken, finds the pusula that runs, and
on Windows keeps the window open when something goes wrong.

### Added

- When port 5190 cannot be used (something holds it, such as a forward that left connections behind), pusula listens on
  a free port on `127.0.0.1` and says so in one line, instead of stopping with "address already in use". Only for the
  default address: a port given with `--urls` or the environment is never changed.
- A pusula that opens the browser (without folders on the command line) records its address in `instance-address` in the state folder (same rules as
  `instance-key`; loopback addresses only). A second double click reads it and opens the running pusula, also when that
  one listens on another port, but only after it proves itself with the key. Only a pusula started without folders on
  the command line records and looks it up. The record is removed when that pusula stops, if it still holds its own
  address; a pusula that crashes leaves it, and the next start checks it.
- On Windows, when pusula owns its console window (a double click), an error now waits for Enter ("Press Enter to close
  this window.") instead of closing the window at once; an exception that nothing handles does the same.

## [0.4.0-rc.1] - 2026-11-02

A pre-release, for trying the downloads before 0.4.0: a double click opens pusula in the browser, and pusula says when
a newer release is out.

### Added

- The downloaded file opens the page in the browser once it listens, so a double click on it is enough. Started again
  while it runs, it opens the pusula that runs instead of stopping with "address already in use", but only a pusula of
  the same user: it proves itself with a random key in pusula's state folder (`instance-key`, readable by that user
  only, made by a pusula that opens the browser); anything else on the port keeps the "port in use" error. `--no-browser` (or
  `--Pusula:OpenBrowser false`) leaves the browser closed. It stays closed over SSH and in `dotnet run` unless
  `--Pusula:OpenBrowser true` is given, and always on Linux without a desktop.
- A notice when a newer release is out: a link in the top bar, a line beside the version on the Sources page and one
  line in the terminal. The downloaded pusula asks GitHub (`api.github.com`) for its latest release when it starts and
  then once a day; that is the only request it makes. Nothing is downloaded and nothing about your files is sent.
  `--Pusula:CheckForUpdates false` turns it off; it is off in `dotnet run`. `GET /api/update` tells the state.

## [0.3.0] - 2026-10-12

What changed since yesterday and since last week, and which Claude Code configuration a source is.

### Added

- **What changed** on the overview: how the folder differs from yesterday and from a week ago. The tokens of every
  session before and after, the files that were added, removed, grew or shrank, and the links that are newly broken or
  no longer broken.
- The source switcher and the **Sources** page say which Claude Code configuration a source is: **global** for
  `~/.claude`, **project** for the `.claude` folder of a project. Contributed by @ketpatil77.

### Changed

- pusula writes files of its own besides `sources.json`: once a day, the first time the overview of a folder is opened,
  a small summary of that folder (about 30 KB for 300 files) in its state folder, `~/.local/state/pusula/` on Linux and
  macOS and `%LOCALAPPDATA%\pusula\` on Windows. A week of them is kept. It still never writes to the folders it shows.

## [0.2.0] - 2026-10-08

One file to download and run on Windows, Linux and macOS; nothing to install.

### Added

- **Choose folder…** also finds folders of linked notes that have no `.obsidian/` folder, recognized by their content
  (an entry note, mostly Markdown files, wikilinks between the notes), and labels them "notes".
- The folder picker and the Sources page name the computer the server runs on, so a page opened from another device
  says whose folders it shows.
- When pusula listens on an address that other devices can reach, it says so in the terminal: there is no login.
- **Downloads.** Every release has one file per platform (Windows x64, Linux x64 and ARM64, macOS on Apple silicon)
  that carries its own .NET: download it and run it, nothing to install. Their SHA-256 sums are on the release page.
  The files are not signed yet; the README says what macOS and Windows ask before the first start.

### Changed

- The page and the default settings (port 5190 among them) are built into the program, so it works the same from
  whatever folder it is started in. A `wwwroot` folder where pusula is started is never served as its page.
- On Windows, **Choose folder…** also searches fixed and removable drives (system folders left out) and treats folders
  with the Hidden or System attribute, such as AppData, as hidden.
- Built and tested on Linux, Windows and macOS on every change.
- Warnings fail the build only in CI (`CI=true`): a newer .NET SDK or a new advisory for a package no longer stops
  `dotnet run` on your machine. `dotnet build -warnaserror` gives the same check locally.

### Fixed

- A folder written after the options on the command line (`--urls … ~/notes`) was silently ignored and the server
  showed the list of sources instead; pusula now stops with one line that says folders go before the options.
- Started without folders on a computer that has no `~/.claude` and no sources file, pusula stopped with a stack
  trace. It now opens with an empty list, and the **Sources** page asks for a folder.
- Where `~/.config` did not exist yet (on a new Mac, for one), no folder could be added on the **Sources** page: the
  sources file had no place. It now goes there anyway, and adding the first source creates the folder.
- A port that is already in use, often by a pusula that is still running, is reported in one line with exit code 1,
  and a start that fails no longer prints the host's stack trace before pusula's own line.

### Security

- Symbolic links that lead to a network location (a `\\server\share` path on Windows) are no longer followed when
  searching, listing, counting or indexing folders. Opening one makes Windows log on to that server with the user's
  credentials, and a link in a folder that someone else made, a cloned repository for one, could use that to collect
  a hash of them. Such a link is skipped, as an entry that cannot be read.

## [0.1.0] - 2026-10-03

The first public release. Runs from source with the .NET 10 SDK (`dotnet run`).

### Added

- **Reading view:** file tree, rendered Markdown (wikilinks, callouts, task lists, tags, embedded notes), links and
  backlinks with their line numbers, quick open (Ctrl+K, Ctrl+O or `/`), reading position kept on Back and reload.
- **Claude Code profile** for `~/.claude`: when each file is loaded (every session, path-scoped rules, descriptions
  of skills, agents and commands, on demand, user-invoked, inactive output styles), estimated tokens per file and per
  session, memory links resolved by frontmatter `name`, project memory indexes.
- **Obsidian vault and Markdown profiles:** Obsidian-style link resolution, tags from frontmatter and from the text,
  the entry note, recently changed and most linked notes.
- **Health checks:** broken links, orphan files, links to notes that are not written yet, frontmatter errors with
  the line they are on.
- **Sources:** a list in `sources.json` that is watched for changes, folders on the command line, and adding or
  removing sources from the browser with a folder picker — from the same machine only, or from a private network
  with `--Pusula:AllowRemoteEdit true`.
- **Live reload** over server-sent events.
- **Safety:** read-only access to the folders shown, only `.md` files served, a host guard against DNS rebinding,
  a strict Content Security Policy, origin checks for every change, scan limits for very large folders.
- English and Turkish user interface; keyboard and touch friendly.
- A synthetic demo in `samples/`; the version is shown on the Sources page and printed by `--version`.

[Unreleased]: https://github.com/faraday208/pusula/compare/v0.4.1...HEAD
[0.4.1]: https://github.com/faraday208/pusula/releases/tag/v0.4.1
[0.4.0]: https://github.com/faraday208/pusula/releases/tag/v0.4.0
[0.4.0-rc.2]: https://github.com/faraday208/pusula/releases/tag/v0.4.0-rc.2
[0.4.0-rc.1]: https://github.com/faraday208/pusula/releases/tag/v0.4.0-rc.1
[0.3.0]: https://github.com/faraday208/pusula/releases/tag/v0.3.0
[0.2.0]: https://github.com/faraday208/pusula/releases/tag/v0.2.0
[0.1.0]: https://github.com/faraday208/pusula/releases/tag/v0.1.0
