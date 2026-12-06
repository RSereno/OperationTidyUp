# Operation Tidy-Up: Mission Poop-astrophe (Godot 4.7.2 Mono / C#)

Levels 1 (living room), 2 (garden party) and 3 (kitchen, with the detergent spray on key 4: 8 charges, works at a distance, shrinks puddles and softens dried mess; Dona Ermelinda arrives early at half way) of the game. Level 2 adds the scraper (key 3) for dried mess, dirty bucket water, bigger puddles and an earlier, harder Buba panic with several exploding special drops. Pick the level on the title screen; finishing Level 1 offers 'Next level'. Everything is built in code (no art assets needed).

## Run
1. Open Godot 4.7.2 **.NET/Mono** editor -> Import -> select `project.godot`.
2. If the build complains about the SDK or target framework, edit `OperationTidyUp.csproj`
   (`Godot.NET.Sdk/<your version>`, `TargetFramework` net8.0 or what the editor suggests).
3. Press F5. Build errors on first compile are possible: this code was written without a compiler.

## Controls
W/S walk, A/D turn, Q/E sidestep, mouse look, Space action (hold to scrub), 1/2/F tool, M mute,
N minimap, L language (EN / PT-PT), Esc pause, Enter/R restart.
Touch: left thumb joystick (up/down walk, left/right turn), drag right side to look up/down, action button, tool chips.
T toggles the touch UI on desktop for testing.

## Optional
Put a photo at `art/custodio.png` to replace the 3D bust of Sr. Custódio.

## Export
Android / iOS / desktop work. Godot 4 C# projects cannot export to Web.

## Android export (Godot 4.7.2 .NET)
1. Install JDK 17 and the Android SDK (command-line tools, platform-tools, build-tools 34, platform 34, NDK r26+).
   In Godot: Editor > Editor Settings > Export > Android, set the Java SDK path and Android SDK path.
2. Project > Install Android Build Template (needed for C# / Gradle builds).
3. Project > Export > Add > Android. Set a unique package (e.g. `com.yourname.tidyup`), enable architectures
   `arm64-v8a` (and `armeabi-v7a` only if you need old phones), and tick "Use Gradle Build".
4. Debug keystore: Godot can use the default debug key. For Play Store releases create your own keystore with `keytool`.
5. Export APK for testing (adb install), or AAB for the Play Store.
Tip: the game already pauses when the app loses focus and uses the touch UI automatically on phones.

## Linux export
Project > Export > Add > Linux. Export templates for 4.7.2 .NET must be installed
(Editor > Manage Export Templates). Output is a self-contained binary plus a .pck.

## Free 3D assets (Kenney furniture kit + animal-dog)
Models load automatically from `res://art/`; anything missing falls back to the built-in shapes.
- `art/furniture/`: loungeSofa, tableGlass, books, bookcaseClosedWide, chairCushion, rugRound, pottedPlant,
  plantSmall1/2/3, trashcan (the 4 bins, tinted in their colour), televisionModern (all `.glb`)
- `art/dog/animal-dog.glb`: Buba. Idle/walk/run animations are picked by name; the names found are printed
  in the Output panel ("Buba animations: ...").
Models are auto-fitted to the room's footprints (collisions don't change). If one faces the wrong way, change its
yaw constant at the top of `Scripts/Assets.cs` (add 180). Kenney's licence is CC0; keep the licence files if you like.


## Menu
The game opens on a main menu (Play, Levels, Settings, Quit) over a slow camera pan of the level. Progress (unlocked levels) and the minimap setting are saved in user://save.cfg; language is saved in user://settings.cfg. The pause screen has a 'Main menu' button.

## Level 4: The Inspection (boss)
Dona Ermelinda enters after 20 s and walks a fixed route of 6 marked spots (gold ring on the floor and minimap), inspecting each for 3.5 s with her white glove. Any mess near her is a strike (3 strikes restart the level). Buba keeps dropping new poops and puddles. Clear all 6 spots to win.

## Shop and coins
Earn 2 coins for every poop dumped or puddle cleaned (4 for Buba's special drops). The shop is in the main menu, the pause screen and the victory panel; the list scrolls. Spend them in the main menu Shop: wide shovel (25, carry 2 poops of the same colour), big bucket (20, mop water lasts longer), non-slip slippers (30), spray refill pack (40, +4 charges), giant shovel (60, carry 3, needs the wide shovel). With a bigger shovel, press the action near another poop of the same colour (away from a bin) to stack it; a bump or slip spills the whole stack. Coins and purchases are saved in user://save.cfg.

## Dropping what you carry
Press the same action button while carrying, away from any bin and with nothing stackable in reach, to put the poop down in front of you, e.g. to grab a different colour first. A stack from the wide/giant shovel is dropped as separate poops.

## Shop unlocks and puddle limits
The spray refill pack and the giant shovel unlock when you reach Level 3 (finishing Level 2 shows 'New items are available in the shop!'). Little poops from Buba's explosion can be stacked with the bigger shovels (they stack with each other, not with the golden one). Puddles now stop growing at a smaller maximum size per level (1.0-1.5 m radius).

## Room tiles and shovel model
`res://art/room/` (wall.glb, wallWindow.glb, floorFull.glb) builds the floor and walls of the living room (levels 1 and 4) and the kitchen walls (level 3); the garden is unchanged. `res://art/tools/shovel.glb` is the first-person shovel (auto-rotated so the long axis is vertical with the blade down; if the dish faces the wrong way change `Assets.ShovelRoll` by 180). Missing files fall back to the old boxes / primitive shovel. Not used yet: floorCorner*, floorHalf, wallCorner*, wallDoorway*, wallHalf, wallWindowSlide. The output log prints the shovel's raw size ("Assets: ... size").

## Pause menu layout
Pause shows only Continue, Shop, How to play, Settings (language, sound) and Main menu (last). How to play is also in the main menu.

## One info line at the top (HUD)
The contextual action hint (e.g. "Pick up", "Dump in bin") now appears at the same top spot as the pop-up messages. Only one shows at a time; a message takes priority and the hint returns when it fades.

## Shovel orientation
`Assets.ShovelFlip` inverts the automatic blade-end detection (the blade showed up at the top of the handle). Set it to `false` to go back.

## Main menu
Play opens the level select. Continue starts the latest unlocked level (what Play used to do). The shop button is gone from the main menu; the shop stays available from the pause menu and the end-of-level screen.

## Lead tongs (shop, from level 2)
35 coins. With the tongs the radioactive poop's pulses no longer knock you back or slow you down (a short message shows instead).

## Super-absorbent mop (shop, from level 2)
45 coins. Puddles shrink 1.7x faster under the mop (the water use per second is unchanged, so each puddle also costs less water).

## Mini pressure hose (shop, from level 3)
50 coins. Dried mess (crusts) comes off 2.5x faster when scraping.

## Bribe treat (shop, from level 2)
40 coins. Buba runs 30% slower during his panic, giving more time to clean up around his drops.

## Menu polish
- New `Scripts/UiKit.cs`: one look for every menu (rounded panel behind each page, pressable buttons with a darker lip, hover grow, click and hover sounds).
- Main menu: panel, breathing title, page fade-in, compact layout on short or narrow screens, keyboard / gamepad focus (arrows + Enter).
- Level select: a card per level with a picture, the level name and its status (Completed / Ready to play / locked).
- Shop: a row per item with a picture, name, description and price (red when you cannot afford it, green when owned), coin counter with a coin icon.
- Pause and victory screens use the same panels and buttons.
- Pictures are drawn in code. To use your own, put PNG files in `res://art/ui/` named `lvl1.png` ... `lvl4.png`, `lock.png`, `coin.png`, and one per shop item id: `shovel2`, `shovel3`, `bucket`, `slippers`, `spray`, `tongs`, `mop2`, `hose`, `treat`. A PNG replaces the drawn icon automatically.

## Pause fix, separate music / sound effects, fading touch controls
- Buba's model animation is frozen while the game is paused (it kept playing in place before).
- Music and sound effects now have separate on/off switches in Settings (main menu and pause menu), both saved. The speaker button on the phone HUD and the M key still switch everything on or off at once. Old saves that were muted start with both muted.
- Touch controls stay fully visible for the first 2 minutes of a level, then fade to 30% (they come back to full while a finger is on them). Change `FadeAfter` / `FadedAlpha` in `TouchControls.cs`.

## Shop scrolling on phones
The shop list scrolls by dragging anywhere on it (a drag never buys an item), and its scroll bar is now 28 px wide with a gold handle.

## Audio buses and volume sliders
- `default_bus_layout.tres` defines two buses under Master: **Music** and **SFX**. `Sfx.cs` routes every sound to one of them and creates the buses itself if that file is ever missing. Open the Audio tab in the editor to see and tweak them (effects like reverb can be added there).
- Mute and volume now live on the buses. The Settings pages (main menu and pause menu) have a volume slider under each of the Music and Sound effects buttons; volumes are saved in `save.cfg`.
- The phone speaker button and the M key still toggle everything at once.
- The main menu Settings page scrolls on short screens.

## Theme and scenes (step 2 of the scenes migration)
- `Themes/tidyup.tres` is the game's UI theme (registered in `project.godot` as the project theme). Open it in the editor to change colours, borders and corners. It holds the button looks as *type variations* (`ButtonGold`, `ButtonBlue`, `ButtonCream`, `CardCurrent`, `ShopOwned`, ...), the panels (`PanelDark`, `PanelLight`), the slider and the scroll bars.
- `UiKit.cs` picks those variations automatically. If the theme file is missing or fails to load, it falls back to the same look built in code, so the game still works.
- `Scenes/LevelCard.tscn` and `Scenes/ShopRow.tscn` are the level select card and the shop item row. Open them in the editor to move things around or change fonts; `LevelCard.cs` and `ShopRow.cs` only expose the nodes (`%IconSlot`, `%NameLabel`, ...) that `Menu.cs` fills in. Keep those unique names if you rename or rearrange nodes.
- Still built in code (next slices): the page layout of the main menu, the pause menu and the victory screen.

## Scripts/Fallback
The code-built fallbacks live in `Scripts/Fallback/`: `UiFallback.cs` (the button, panel, slider and scroll bar looks used when `Themes/tidyup.tres` does not load) and `IconView.cs` (the drawn icons used when there is no PNG in `art/ui/`). `UiKit.cs` keeps only the theme logic.

## Cutscenes
Short 3D scenes played inside the real level, driven by `Scripts/Cutscene.cs` (own camera, letterbox bars, typewriter captions, Skip button; a click / tap / Space shows the next shot, Esc or Skip ends it).
- **Intro:** once per run of the game, before the main menu (Sr. Custódio gets the phone call).
- **Before each level:** `pre1`..`pre4` (two shots). It plays when you press Play / Continue / Next level, not on Restart.
- **After each level:** `post1`..`post3` (two shots) before the victory panel. After level 4 the **ending** plays instead (Dona Ermelinda's inspection and Buba's last surprise).
- Captions are `cut_*` keys in `Loc.cs` (EN + PT-PT). Shots are listed in `BuildShots()`; each is a camera start / end, a look-at start / end, a duration, a caption and an optional action.
- The scenes use a built-in Sr. Custódio model (boxes and spheres), the real Buba and a second Dona Ermelinda. Actors stand on an open spot found near the player start (`PickStage()`).
- If anything throws, the cutscene is skipped and the game carries on (the error is printed in the Output panel).

## Sr. Custódio in the cutscenes
He now wears a cleaning apron and bright yellow rubber gloves, holds a mop in his left hand and has a panicked face (huge eyes, raised eyebrows, open mouth, sweat drops, messy hair). He is built in `BuildHero()` in `Cutscene.cs`.

## Cutscene script (v2)
The cutscenes follow the written storyboard: intro, before/after levels 1-4, and two endings chosen by the strikes of the final inspection
(0 strikes = "The Usual Luck", 1-2 strikes = "The Redemption"), then a credits card with the game title. All captions are in `Scripts/Loc.cs` (`cut_*`, EN + PT-PT);
shots live in `Cutscene.BuildShots()`. Still skippable at any time (Skip button, Esc, or click/Space for the next shot).

## Star Birds inspired menus
The look follows the reference screenshots (the layout and colours only; all art is original): a violet side bar on the left with the title, an inner rounded panel with
the main buttons (Play, Continue, How to play) and round buttons at the bottom (quit, language, settings). Level select, settings, how to play and the shop open as
panels on the right, with a dark pill title and a dark list area. On narrow phone screens only one of the two is shown at a time. Buttons are chunky blue with a darker lip,
white bold text (Poppins Bold in `fonts/`, OFL licence; delete it to use the default font).
- Colours and shapes: `Themes/tidyup.tres` (new variations PanelSide, PanelInner, PanelList, Pill, PanelCap).
- The language button shows the flag of the current language (`flag_en` / `flag_pt`; put your own PNGs in `art/ui/` to replace the drawn ones).
- Layout: `Scripts/Menu.cs` (`Fit()` decides wide / narrow). The in-game pause and victory panels pick up the new colours automatically.

## Update check
On the main menu the game asks GitHub (once per run, silently) for the latest release of `Cfg.Repo` (`RSereno/OperationTidyUp`). If its tag is newer than the game's version
(`application/config/version` in project.godot, currently 0.71), a green "New version" button appears in the side bar and opens the release page.
- Bump `config/version` for every release (tag `v0.72` -> `0.72`), otherwise the game thinks it is outdated or up to date incorrectly.
- Android needs the **Internet** permission enabled in the export preset (Permissions > Internet). The repository must be public for the check to work.
- On portrait / narrow screens the menu block is now centred vertically instead of sitting at the top.

## Automatic version on release
`tools/set_version.sh <tag>` writes the version from the release tag into `project.godot` (and the Android version name/code in `export_presets.cfg` if present).
Add this step to your GitHub Actions workflow, after checkout and before the export step:

```yaml
      - name: Set version from the release tag
        run: ./tools/set_version.sh "${{ github.event.release.tag_name || github.ref_name }}"
```
Works when the workflow runs on `release: published` or on a pushed tag. If your workflow is triggered some other way, pass the tag name yourself.

## Mop models
`art/tools/mop.glb` (wood handle, red grip, cream strands) and `art/tools/mop2.glb` (teal handle, orange grip, fluffy blue strands, used once the super-absorbent mop is bought)
are low-poly models (about 400 triangles each) generated by `art/tools/make_mop.py` (`python3 make_mop.py` rewrites them; colours and sizes are at the bottom / top of the script).
They are modelled upright (handle on Y, head at the bottom), loaded by `Assets.PlaceUpright` and scaled to the same size as the old primitive mop. If `mop.glb` is missing the old shapes are used.
Replace either file with your own model (keep it upright) and it is picked up the same way.

## Shop as a phone
The shop (opened from the pause screen or the end-of-level panel) is drawn as Custódio's phone: dark rounded body (`PanelPhone` in the theme), notch, a "TidyMart" app bar with his coins,
the item list and a Close button, held by two yellow gloves (`Hand()` / `PlaceGloves()` in `Menu.cs`). The 3D scene stays visible behind it. A purchase shows a
"Delivered to your door!" bubble (`Delivered()`). On short landscape phone screens the list switches to two columns. Texts: `shop_app`, `shop_sub`, `shop_delivered`, `shop_close` in `Loc.cs`.
