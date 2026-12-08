# DeliriumPlus SA by AdriiSuizo 0.6.9

## Español

Actualización de estabilidad para PC. El instalador ya no distribuye FxsFuncs ni Urbanize (que depende de FxsFuncs). El informe del [caso #9](https://github.com/AdriiSuizo/sa-delirium/issues/9) sitúa el cierre fatal en FxsFuncs durante la partida, incluso sin saltar. Este cambio evita cargar ese extra en una instalación nueva; no asegura resolver todos los cierres.

Las físicas y las animaciones del mod no cambian. El RAR de arrastrar y soltar de la 0.6.8 no incluye FxsFuncs ni Urbanize y sigue siendo la descarga recomendada. Android no cambia.

Si ya tienes una copia de la 0.6.8 instalada con Setup, haz una copia de tus partidas y usa el instalador nuevo con una instalación limpia en una carpeta aparte. No sobrescribas la copia anterior ni arrastres su carpeta de extras a la nueva. Si el juego todavía se cierra, informa si sucede también sin saltar y adjunta el texto de crash-report.txt.

### Compatibilidad con mods de primera persona

Con el juego en pausa, abre **Opciones → Delirium + Plus by AdriiSuizo** y cambia **Cámara IV** a **IV: acciones + vehículos**. Eso desactiva la cámara IV de combate y el cambio de hombro a pie sin quitar las otras cámaras. Para desactivar todas, elige **Cámara IV: no**. Si no aparece en el menú, con el juego cerrado edita la sección existente `[Camera]` de `DeliriumSA.ini` y pon `Groups=6` (sin cámara de combate) o `Groups=0` (sin cámaras IV). Si tu mod también usa la rueda al apuntar, prueba `AimWheelZoom=0` en la misma sección. No se ha verificado la compatibilidad con todos los mods de primera persona.

## English

PC stability update. Setup no longer delivers FxsFuncs or Urbanize, which depends on it. The crash report in issue #9 places the fatal error in FxsFuncs during gameplay, even without jumping. A new install will no longer load that add-on; this does not establish a fix for every crash.

Mod physics and animations are unchanged. The v0.6.8 drag-and-drop RAR does not include FxsFuncs or Urbanize and remains the recommended option. Android is unchanged. Back up saves and install into a separate clean copy instead of installing over your old folder.

### First-person mods

Open **Pause → Options → Delirium + Plus by AdriiSuizo** and set **IV camera** to **IV: actions + vehicles** to disable the on-foot combat and shoulder camera while keeping the other camera groups. If the option is missing, close the game and set `Groups=6` under `[Camera]` in `DeliriumSA.ini` (or `Groups=0` to turn all IV camera groups off). If your first-person mod also uses the aiming mouse wheel, try `AimWheelZoom=0` under the same section. Compatibility with all first-person mods has not been verified.
