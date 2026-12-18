# DeliriumPlus SA 0.7.3 · PC · Full guide

[Front page](../README.md) · [Español](GUIA.es.md) · **English** · [Português](GUIA.pt.md)

**Classic GTA San Andreas 1.0 US on Windows.** If you start from a clean game, pick the **RAR with extras**. You need a compatible copy of GTA IV for the first import. Advanced graphics and stunts are prepared separately.

| What you already have | Download one option only |
|---|---|
| The clean game | `DeliriumPlus-SA-0.7.3-ModLoader-extras.rar` |
| ASI Loader and Mod Loader installed and working | `DeliriumPlus-SA-0.7.3-Solo-ModLoader.zip` |

0.7.3 installs by extraction. Always start your own `gta_sa.exe`. This edition is single player. Definitive Edition and multiplayer clients are not supported.

The helper tools keep their Spanish file names and messages: **Comprobar audio.cmd** is the audio check and **Preparar extras.cmd** is the extras wizard. The in-game menu appears in English unless your game is in Spanish.

## First install

1. Close GTA. Back up your saves and your game folder. Make sure you can write to that folder.
2. Extract **everything** in the download next to `gta_sa.exe`. You should end up with `modloader\SA Delirium\SA-Delirium.asi` inside the game folder. Avoid `modloader\modloader` and a subfolder named after the RAR.
3. With GTA closed, run **Comprobar audio.cmd** once. If it reports a problem, follow the FAQ below before playing.
4. Start `gta_sa.exe`. When it asks for the source, select **GTAIV.exe** from your full GTA IV installation for PC, or a **compatible GTA IV ISO for Xbox 360**. Wait for the import notice and close the game.
5. To play the base mod, start `gta_sa.exe` again. To add advanced graphics or Bullet Time, follow the next section before starting it again. Look for **Options → Delirium + Plus by AdriiSuizo**.

The RAR includes Ultimate ASI Loader, Mod Loader, GInput, CLEO and CLEO+, SilentPatch, Framerate Vigilante, Widescreen Fix and windowed mode. The ZIP uses the loaders you already have. Both include the Delirium trainer and respect an external GInput. Do not duplicate these components. Proper Fixes and UltimateFP are external.

## Advanced graphics and Bullet Time

This step is optional. You do it once, with San Andreas closed. The data is generated on your PC from your own games.

| Wizard option | What you have to select |
|---|---|
| 1 · Advanced graphics | The compatible `GTAIV.exe` for PC. It prepares the 18 tables for lighting, clouds, water and materials. This option needs the PC edition even if you used an ISO for the base. |
| 2 · Bullet Time | Your European ISO of **Total Overdose for PS2**, edition `SLES_534.92`. It prepares 172 clips and enables the full mode. |
| 3 · Both | The two files above, in that order. |

1. These extras need **64-bit Python 3.12** with the `py` launcher. Open a terminal in the folder that contains `gta_sa.exe` and install the wizard's components with this command.

   ```powershell
   py -3.12 -m pip install -r "DeliriumPlus\requirements.txt"
   ```

2. Double-click **Preparar extras.cmd**, choose 1, 2 or 3 and select your files. Wait until it finishes. Only the wizard needs Python.
3. Start the game. In **Graphics settings** you can choose the Light profile. For the stunts use **Delirium settings → Bullet time: full** in third person.

## Updating from another version

1. Close the game. Move the old mod, `DeliriumSA.ini` and `DeliriumSA-local-v3` out of the GTA folder. That way you can go back, and 0.7.3 will create its new settings and data. Keep your saves.
2. If you had the direct edition, also move its `DeliriumSA.asi`, `sa_delirium_bootstrap.dll`, its `_avx2` variant and `IVDriverPose.asi` if they exist. Check the game root, `scripts` and `plugins`. Leave other mods' files alone.
3. If both loaders work, use the ZIP. Extract everything, including `DeliriumPlus` and `Preparar extras.cmd`. Run `Comprobar audio.cmd` and repeat the import and the extras you want. Set your preferences again from the menu. Copying a whole old INI can switch off new options.
4. To go back, restore the mod, its settings and its cache together from your backup.

## FAQ

**Do I have to change the profile to get the optimisation?** It applies automatically when the matching effects are in use. You can keep your current settings.

**Does it close when starting or loading a game?** With GTA closed, open `Comprobar audio.cmd` next to `gta_sa.exe`. If it says **OK**, leave the audio as it is. This check detects one specific fault of the old `vorbisFile.dll` loader when `vorbisHooked.dll` is missing.

If it detects that fault, select the original `vorbisFile.dll` from your own clean copy of **San Andreas**, or the original `vorbisHooked.dll` from your backup. Check the path and type **SI** to confirm. The tool compares the SHA-256 fingerprint before copying. If you do not have the file, cancel and recover the originals from your installation media. Avoid downloading loose DLLs.

- With the `winmm.dll` from the RAR, the tool restores `vorbisFile.dll` and saves the previous loader as `vorbisFile.dll.antes-Delirium072.bak`.
- If you use the old loader without that `winmm.dll`, keep the loader and put back only the missing file.
- If it finds an unknown version, the tool stops without changing it. To undo a repair, close the game and restore your backup. Extracting the files does not by itself repair a damaged installation.

**Where is the EXE installer?** There is only a RAR and a ZIP. The ASI carries the internal tools that prepare the local data the first time. You can see them in a `.Delirium-ModLoader-…` folder. You do not have to run them by hand.

**Is copying GTAIV.exe enough?** You need the GTA IV installation with its files. The file picker uses the executable to find it. The import of this version was checked with GTA IV from Steam. The Xbox 360 option is kept without a new test of that edition.

**Do I need Total Overdose to play?** Only if you want its stunts. You can prepare graphics without installing Bullet Time. To add it later, close GTA and use option 2.

**What if a table or a bank is missing?** With GTA closed, run the wizard again. If it reports different files or a damaged cache, move `DeliriumSA-local-v3` and `DeliriumSA.ini` aside and repeat the installation from step 3. Do not mix data from two versions.

**Why is the menu missing, or why does it hang while loading?** First check that the clean game starts, that you use the compatible classic 1.0 US edition and that the path in step 2 is right. Close other instances. Try without other mods and make sure there is only one copy of each loader. If it still fails, say whether it happens when opening the game, starting a new game or loading. Attach `SA-Delirium-ModLoader.log` and `modloader\modloader.log` if they exist, hiding your personal paths.

**The controller does not respond?** GInput needs XInput 1.3 from 32-bit DirectX. Make sure there is only one controller manager. If you already had GInput, your configuration may differ from the default controls.

**How do I remove it?** Restore your clean copy. Shared folders may hold files from other mods or from the game. Keep your saves apart.

See `Documentacion` in the download for credits and licences. The credits history also lists contributions to earlier editions.

## What it adds

- **Bullet Time** adds dives in several directions, a front wall bounce, a side wall run and a stunt exit from a moving car. You can also bounce off a parked car. On the front bounce you can push off while walking and keep the slow motion until you land.
- **Graphics** add moving shadows, sunlight, soft fog and volumetric clouds. Asphalt, water and car paint change with the weather.
- **The trainer** lets you set the time minute by minute or speed up the day cycle with the menu closed.

## Bullet Time

Go to **Options → Delirium + Plus by AdriiSuizo → Delirium settings**. Choose **Bullet time: full** for the stunts, **dive only** for the free dive or **off** to disable it. You can switch the visual effect off separately. In **Graphics settings** you can choose the **Light** profile if you need a smoother game.

Try it in free roam and in third person, with room to land. The full stunts need the animation bank from Total Overdose PAL (PS2, SLES_534.92). If you use UltimateFP, go back to third person.

| Move | How to do it |
|---|---|
| Free dive | With a pistol equipped, choose a direction and press jump. Hold aim to extend the slow motion. |
| Front bounce | Face a wall, walk straight at it and press jump once. Avoid diagonals. |
| Wall run | Stand parallel to the wall. Push clearly towards the wall side and press jump once. |
| Stunt exit | While driving, hold **X** on the keyboard or **D-pad ↑** on a controller. When CJ leans out, keep holding and press the exit-vehicle key, usually **F** or **Y**. |

If you press only **F** or **Y**, CJ leaves the vehicle the usual way. If CJ does not lean out, check your speed, the room beside the door and whether another function uses that button. Release the hold button before confirming to cancel.

## Default controls

| Action | Keyboard and mouse | Xbox controller |
|---|---|---|
| Enter or leave cover | B | RB |
| Switch shoulder while aiming | 1 | D-pad ← or → |
| Change zoom while aiming in third person | Wheel | Press right stick |
| Move the camera closer or farther while aiming | V | Select / Back |
| Open the trainer in game | F7 | D-pad ↓ + X |
| Pick a row or change an option | ↑ ↓ or ← → | D-pad |
| Apply | Enter | A |
| Close | Backspace or F7 | B |

### Time and timelapse

1. Open the trainer and press **↑** once to reach **Hora** (time).
2. Use **+ / −** or **→ / ←** to change one minute. Hold to repeat.
3. Press **Enter** or **A** to start the timelapse. You can close the menu. It advances **20 game minutes per second** and the clouds follow the clock.
4. Go back to **Hora** and press **Enter** or **A** to return to normal speed. Use the time setting outside missions.

## Credits

Direction and integration by **AdriiSuizo**. Testing by **Grifinn**. Development assisted by OpenAI Codex (GPT-6) and Claude. Thanks to PVCPC and contributors for Delirium Physics and to SuperSloppers for Large Steal Car 4. External projects and components keep their own credits and licences.
