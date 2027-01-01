# DeliriumPlus SA 0.8.2 · PC

## 0.8.2 PC · RF

- **Portal Gun.** Place one portal on the road and the other on the underside of the Grove Street bridge to build up speed in a falling loop. Travel through on foot or by car. For vehicles, use large portals and line up the bottom edge with the ground.
- **Gravity Gun.** Hold an object or a pedestrian and push them through a portal. Their outline stays visible on the other side.
- **Vehicles and falls.** CJ can break a locked car’s window, hotwire it and drive away. If someone drags him out, he falls with physics and you regain control as he gets up. High falls and short landing rolls now have separate transitions.
- **Combat.** This release revises weapon grips, vehicle cover, vaults, grenades, the M4 camera and the sniper scope. Muzzle flashes follow the barrel through Bullet Time dives and track the firing hand when dual wielding.

**Upgrading from 0.8, 0.8.1 or an earlier 0.8.2 build** with GTA IV data already imported? Close the game. From the **Solo-ModLoader** ZIP, replace `modloader/SA Delirium/SA-Delirium.asi` and copy `Umbral.pcm` next to `gta_sa.exe` for portal audio. Keep your INI, saves and local data.

**To try the Portal Gun**, enable **Options → Delirium → Weapons → Gravity Gun** and restart the game. While on foot and outside a mission, press **P**. Hold the right mouse button to aim, left-click to fire and press **R** to switch colors. **N** changes size and **U** closes both portals.

**On an Xbox controller**, open the trainer with **D-pad down + X** and select Portal Gun. Aim with **LT**, fire with **RT** and tap **LB** to switch colors. **LT + D-pad up** changes size. Release both triggers and tap D-pad down to close both portals.

**More controls**

- Press **J** for purple or **L** for blue. On a controller, hold **LT** and press left or right on the D-pad. Both portals need enough space to grow.
- **K** equips the Gravity Gun. Hold the left mouse button to grab and scroll to change distance. To throw, hold the right button as well, then release it.
- With a supported firearm, **Shift** jumps normally while you’re not aiming. While aiming, press **Space** to roll in the **WASD** direction or **Shift** to dive with Bullet Time enabled in **Options → Delirium → Combat**.

**Known issues.** A dark strip can appear beside the purple rim during some vehicle crossings. The underside of a box may look too dark and part of the Portal Gun may clip into the ground when CJ falls. A few isolated stalls during testing remain unexplained.

## 0.8.1 PC

- Bullet Time supports aiming and shooting after a head-on wall plant without the Total Overdose ISO. Firing or jumping on keyboard no longer triggers a voluntary fall. B still triggers it.
- Arms carry the weapon grip with the torso during stunts. The wall exit camera leaves room for the reticle.
- In the pause menu, open **Options → Delirium → GTA IV camera → Sensitivity**. Set **General**, then **Aim on foot**. Each view multiplies the general rate. For example, 150% and 80% give 120%. All start at 100%. First-person mouse and controller settings still apply.
- Wrist seams are skipped if the texture is missing or the render state is invalid when loading a rifle save.
- To update from 0.8, close the game and replace only `modloader/SA Delirium/SA-Delirium.asi`. Keep your INI and local data. Avoid stacking two packs of add-ons.

## 0.8 PC · R8 · First-person camera and steering wheel

- The camera follows CJ’s head as he opens the door, sits down, slides across from the passenger seat and gets out. You can still look around as he gets in.
- CJ’s hands and the steering wheel follow the same body and suspension movement.

To upgrade from R7 on PC, close the game and replace only `modloader/SA Delirium/SA-Delirium.asi`. Keep your settings, saves and local GTA IV data.

## 0.8 PC · R7 update · Bullet wounds

- Paint and bodywork use the same cut. Occupants inherit the car's motion and look for room to stand. Ambient traffic brakes for debris.
- Moving exits adapt the IV animation to the door width before physics takes over.
- When you jump from a moving car in bullet time, the camera keeps the crosshair clear during the dive and follows CJ as he rolls, even without the optional animations. During a regular exit, CJ gets up only once after rolling.
- In first person on foot, the body follows the camera past 75°. CJ keeps his head in reflections.
- The trainer puts the Gravity Gun away before granting a weapon set. Bullet wounds follow the skin while running. CJ only gets a wound when a hit costs him health. Hits absorbed by armour no longer flash a wound.
- With sufficient free memory the stock 50 MiB streaming budget increases to 128 MiB. Set `StreamingMB=0` under `[DeliriumSA]` to keep the game setting. Existing custom limits are preserved.

## 0.8 — PC · December 24, 2026
- Progressive red Gravity Gun attraction with category- and mass-specific pull and speed limits.
- Eligible movable/breakable props and detached katana pieces are included; fixed scenery, pickups, mission and cutscene objects are excluded.
- Up to three contact-connected layers, ellipsoidal support, native SA gravity compensation (20 m/s²) and ragdoll gravity (9.81 m/s²), soft inward magnetic pressure and tangential sliding when blocked below the nucleus. No fixed slots. Release includes connected outer layers.
- Other PC FinalV5 features remain unchanged; Android is not part of this update.


## Settings carried over from 0.7.5

New installations start with **GTA SA Plus** for classic driving, improved physics and demanding visual effects off. **GTA IV** selects IV movement, combat, driving and weapons. **Delirium** enables the extras. You can change individual settings and restart when prompted.

In **Blood & blades**, turn on **Katana MGR** and select **Grid**, **Energy** or **Target**. Katana MGR enables the two-handed guard. The guide passes behind CJ and Grid gains contrast when looking down. Chainsaw aim has its own switch. Move the mouse to look up and down. Q/E and the D-pad rotate the plane. Hold attack and move the mouse sideways or use the right stick to turn the blade. Release attack to cut. The box indicates a nearby target. Range and blade intersection determine the result.

**Performance** is independent. Auto selects the lowest tier indicated by RAM, CPU and GPU at load time. Low reduces simulation distance and the number of active bodies, fragments and drops. Individual switches stay as set.


Extract the contents next to `gta_sa.exe`. No installer is required. If GTA IV data is missing, SA closes on launch and Windows opens a file picker. Select `GTAIV.exe` or a supported Xbox 360 ISO from your legal copy. Restart SA once the import is complete. If you cancel, SA stays closed. When updating, keep `DeliriumSA.ini`, your saves and `DeliriumPlus-Guardados`. Replaced data is backed up in `Delirium-anterior`.

Use classic San Andreas 1.0 US on Windows. Back up saves, DeliriumPlus-Guardados and DeliriumSA.ini before updating. Close SA. Extract the extras RAR beside gta_sa.exe, or use the smaller ZIP if you already have ASI Loader and Mod Loader. Keep your settings and saves when upgrading. Check audio with Comprobar audio.cmd.

On the first public launch, select GTAIV.exe from your licensed PC installation or a compatible European Xbox 360 ISO from your own copy. Use PC for the weapon models. Preparation is local. Cancelling or choosing an invalid source closes SA. Restart when ready. Choose Pause → Options → Delirium → Combat → Bullet time → Full. Move toward a clear wall or face along it, then jump toward it. Dive only keeps slow motion without wall jumps. Total Overdose is optional. If you already have your PAL animations, they are used automatically. Only to import these optional animations, close SA and run `Preparar extras.cmd` with your PAL PS2 ISO (SLES_534.92), Python 3.12 x64 and the packages in `DeliriumPlus/requirements.txt`.

Press F7 or D-pad down + X. Arrows or D-pad browse five groups. Enter or A opens a group or applies a choice. Backspace or B goes back. Under Weapons, select pack 4, 5 or 6 for the knife, katana or chainsaw. Hold Tab or LB and point with the mouse or right stick. Cycle with the scroll wheel or D-pad left and right, then release to equip. V or Back cycles cameras. Aim at a supported pedestrian within four metres, hold attack, orient the blade guide and release. For bullet time, jump with a pistol equipped and keep aiming. Move the mouse or right stick as you would on foot. The camera sways gently without steering your aim. Change preferences in Pause → Options → Delirium.

### Free roam

- **Fists and last weapon.** On foot, stop aiming and tap Tab or LB to switch to bare hands. Tap again to draw your previous weapon, including brass knuckles. Hold to open the wheel.
- **Icons.** In Delirium settings → Weapons → Weapon icons, choose Original, Monochrome or Colour. Both sets by The Grifinn apply to the HUD and wheel. HUD layout is a separate setting.
- **Grip and effects.** The CJ section lets you adjust how CJ holds the AK, SMGs and RPG. In General, you can toggle wheel sound, wheel fade and weapon lighting independently. Weapons cast shadows when moving shadows are on.

- **Trainer**. Open Delirium settings → General to switch the trainer menu on or off. Turning it off disables F7 and the controller shortcut. You can turn it on again from the pause menu.
- **Garage**. On foot, press F7 and open the vehicle category. Use left and right to change category, up and down to preview and Enter to confirm. Paint may vary.
- **Blade controls**. Hold right mouse with the katana or chainsaw. Move the mouse to look around, use Q and E to rotate the plane and hold middle mouse to shift the cut. Hold left mouse to adjust the angle and release it to strike. Release right mouse to resume normal speed.
- **Gravity Gun**. Enable it under Funny stuff in F7. Aim with right mouse, press Q to switch between beam and shockwave and hold left mouse in beam mode to grab. While holding a target, tap U or RB to toggle attraction. Releasing it resets the beam. In the air, press B to enter ragdoll. Lower the weapon and tap Tab to holster or draw it.
- **Stunt exit**. Drive a regular car (including sports cars, sedans and vans) at 57–127 km/h (36–79 mph), or ride a motorcycle forward at 48 km/h (30 mph) or faster without a passenger. Use a clear straight outside missions, with room to the left, without aiming or firing. Tested with a Sultan at 70 km/h. These limits apply to the stunt only. Hold Q to lean out and press E to jump. Release Q before pressing E to cancel.
