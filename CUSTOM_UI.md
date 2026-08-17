# Custom UI Refresh

This fork applies a custom, non-gameplay visual redesign to osu!lazer's
application shell: a dark vertical navigation rail, light contextual
surfaces, muted monochrome palette, and a soft mint accent. It is
maintained on the `feature/ui-refresh-phase-1` branch (and its
successors) on top of an otherwise unmodified upstream checkout.

**Gameplay is entirely out of scope for this customization.** Nothing in
this document, and no file listed as "converted" below, touches ruleset
logic, scoring, timing, input handling, replays, difficulty/pp
calculation, or networking. See "Non-negotiable gameplay boundary"
below for how that is enforced.

## Visual direction

- Deep charcoal (`#202124`) vertical navigation rail docked to the left
  screen edge, replacing the previous horizontal top toolbar.
- Light, semi-translucent contextual surfaces (`#ECEEEC`/`#F3F4F2`)
  for cards and panels, with thin low-contrast borders and soft
  drop shadows rather than heavy gradients or glass effects.
- A desaturated mint/aqua accent (`#82C6B6`, softened to `#B6D8D0` for
  fills) for selection states and primary highlights.
- Rounded geometry on a small named scale (10 / 14 / 18 / 24px) and an
  8-based spacing scale, instead of the dozens of ad-hoc magic-number
  radii/spacings that exist throughout the upstream codebase.
- Restrained animation: existing osu!framework easing/duration
  conventions are reused as-is; no new decorative or continuous
  animation was added.

## Where the design tokens live

`osu.Game/Graphics/UIRefresh/DesignTokens.cs` is the single source of
truth for the custom palette, corner-radius scale, and spacing scale.
It is a plain static class (no DI/caching needed, since every value is
a compile-time constant) and is intentionally **not** merged into
either of the two existing colour systems:

- `osu.Game/Graphics/OsuColour.cs` also carries gameplay-semantic
  colour lookups (`ForHitResult`, `ForRank`, star-difficulty spectrum)
  that must stay untouched by a shell reskin.
- `osu.Game/Overlays/OverlayColourProvider.cs` is a per-overlay
  HSL-derived hue ramp (9 fixed hues, ~25 live instances at once); it
  is not a good home for global, singleton shell-level constants.

`DesignTokens` is a new sibling concept, following the same "global
instance cached once" spirit as `OsuColour` without touching either
existing system. Existing public radius constants used as cross-file
contracts elsewhere in the codebase (e.g. `ShearedButton.CORNER_RADIUS`)
were deliberately left alone.

## Reusable custom components

- `osu.Game/Graphics/UIRefresh/DesignTokens.cs` — colour / radius /
  spacing tokens (see above).
- `osu.Game/Graphics/UIRefresh/RefreshedPanel.cs` — the base rounded
  "card" surface (thin border, soft shadow, faint inner top highlight)
  used by the main-menu dashboard sidebar. Intended as the shared
  building block for further card-based UI in later phases.
- `osu.Game/Screens/Menu/MainMenuDashboardSidebar.cs` — the light
  contextual sidebar shown alongside the main menu (profile summary +
  notifications shortcut). Includes a small private `ClickableCard`
  helper (a `RefreshedPanel` with hover/click handling) local to this
  file; promote it to `UIRefresh` if a second screen needs the same
  pattern.

## Screens converted so far (Phase 1)

- **Global navigation** (`osu.Game/Overlays/Toolbar/*`): the toolbar
  was converted from a horizontal top bar to a vertical rail docked to
  the left edge. All 15 pre-existing destinations, hotkeys, and toggle
  behaviours are preserved:
  - Top group: Home.
  - Middle group (scrolls if the window is short): ruleset selector
    (now a vertical 4-item mini-stack instead of a horizontal
    scrolling strip), Beatmap Listing, Rankings, Chat, Social,
    Wiki, News, Changelog, Now Playing, Clock.
  - Bottom group: Notifications, User/Login, Settings (given a
    permanently-elevated background so it reads as its own distinct
    slot, per the reference image).
  - `Toolbar.RAIL_WIDTH` (76px) replaces the old `Toolbar.HEIGHT`
    constant; `OsuGame.cs`'s `toolbarOffset`/padding logic was
    updated from `Padding.Top` to `Padding.Left` accordingly. The
    existing horizontal side-overlay "push" parallax
    (`adjustGlobalScreenOffset`) needed no changes, since it already
    operates purely on the X axis.
  - `SettingsOverlay` needed **no code changes** to coexist with the
    rail: it already slides in relative to `overlayOffsetContainer`,
    which now carries the rail's width as left padding, so Settings
    correctly begins right after the rail rather than underneath it.
- **Main menu** (`osu.Game/Screens/Menu/MainMenu.cs`): a new
  `MainMenuDashboardSidebar` was added alongside the existing
  logo/button system, showing a profile summary card (avatar,
  username, supporter/sign-in status — sourced from the already-
  resolved `IAPIProvider.LocalUser`, no new network requests) and a
  notifications shortcut (sourced from the already-resolved
  `INotificationOverlay.UnreadCount`). The existing `ButtonSystem`,
  `OsuLogo` proxying, intro sequences, and all button actions
  (Solo/Multiplayer/Edit/Exit/etc.) are untouched.

## Screens still using the original design

Everything else: song selection and the beatmap carousel, settings
content panels, notifications panel, confirmation dialogs, context
menus, tooltips, profile screen, multiplayer lobby/lounge, results
screen, and all overlays not listed above. These are documented targets
for later phases (see the original brief's phase breakdown) and have
not been touched.

## Known limitations

- The main menu's `ButtonSystem`/logo fan-out is still centred across
  the *entire* available width and is not yet aware that
  `MainMenuDashboardSidebar` reserves a fixed-width column on the
  left. On very narrow windows the expanded button layout could
  visually crowd the sidebar. Re-centering the button system within
  the space to the right of the sidebar was deliberately deferred, as
  it required touching `ButtonSystem`/`ButtonArea`'s layout and the
  cross-screen-space `OsuLogo` proxy/tracking mechanism — one of the
  most fragile, most gameplay-adjacent-navigation parts of the main
  menu, per the codebase survey done before implementation.
- `TransientUserStatisticsUpdateDisplay` (the small "your rank/pp just
  changed" popup that appears briefly next to the user's avatar after
  a score submission) was adjusted only enough to stop it crashing the
  new vertical icon layout (see below); its grow/shrink animation now
  expands the whole rail row's height instead of only growing
  sideways. This is a rare, transient element and was not restyled
  further in this phase.
- The rail groups destinations under three fixed sections with no text
  labels (icon-only, matching the reference image); if the rail ever
  needs to host substantially more destinations than today's 15, the
  scrollable middle section will start scrolling on shorter windows —
  by design, to avoid ever overlapping icons.

## Likely upstream merge-conflict areas

Any upstream change to `osu.Game/Overlays/Toolbar/*.cs`,
`osu.Game/OsuGame.cs` (specifically the `toolbarOffset` property and
`UpdateAfterChildren()`), or `osu.Game/Screens/Menu/MainMenu.cs`'s
`AddRangeInternal`/`OnEntering`/`OnSuspending`/`OnResuming`/`OnExiting`
methods is likely to conflict, since this customization touches those
same regions. The rest of the diff is additive (new files under
`osu.Game/Graphics/UIRefresh/`, a new `osu.Game/Screens/Menu/
MainMenuDashboardSidebar.cs`, and a new localisation strings file),
which should rebase cleanly against upstream changes elsewhere.

## Updating or disabling the custom UI

There is currently no runtime theme toggle / fallback to the original
toolbar or main menu — implementing one cleanly would require
duplicating the toolbar's layout code behind a branch, which was out
of scope for Phase 1 (see the original brief's guidance on this). To
temporarily revert to the stock appearance, check out the commit
before this branch's history, or `git diff`/`git checkout` the
specific files listed under "Screens converted so far" against the
`upstream/master` branch.

## Non-negotiable gameplay boundary

None of the files touched in this phase are reachable from
`osu.Game/Screens/Play/`, `osu.Game/Rulesets/`, `osu.Game/Scoring/`, or
`osu.Game/Online/` gameplay-submission code. Specifically checked
during implementation (see the pre-implementation codebase survey):

- The toolbar folder has no direct `APIRequest`/network/auth calls of
  its own (`ToolbarUserButton` only *reads* `IAPIProvider.State`/
  `LocalUser`, both read-only reactive bindables; the actual
  `api.Login(...)` call lives three layers downstream in
  `osu.Game/Overlays/Login/LoginForm.cs`, untouched).
- `ToolbarRulesetSelector` still binds to the same global `ruleset`
  Bindable as before — restyling its layout did not change what
  Bindable it reads from or writes to, so ruleset switching semantics
  are unchanged.
- `MainMenuDashboardSidebar` only *reads* `IAPIProvider.LocalUser` and
  `INotificationOverlay.UnreadCount` (both already resolved elsewhere
  in `MainMenu.cs` prior to this change); it issues no new requests
  and gates its login prompt through the existing `LoginOverlay`.
- `MainMenu.cs`'s edits are limited to adding/fading a new sibling
  Drawable; every existing button action (`OnSolo`, `OnMultiplayer`,
  `OnEditBeatmap`, `OnDailyChallenge`, `OnExit`, etc.), the
  `IntroScreen`/`Loader` handoff, and `OsuLogo` proxying are untouched.
