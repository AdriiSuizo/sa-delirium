# DeliriumPlus SA 0.7.3 · PC

<p align="center">
  <img src="docs/media/deliriumplus-readme.gif" alt="DeliriumPlus SA en acción" width="816">
</p>

**[Descargar DeliriumPlus SA 0.7.3 para PC](https://github.com/AdriiSuizo/sa-delirium/releases/tag/v0.7.3)**

**GTA San Andreas clásico 1.0 US en Windows.** Si partes del juego limpio, elige el **RAR con extras**. Necesitas una copia compatible de GTA IV para la primera importación. Los gráficos avanzados y las acrobacias se preparan aparte.

| Lo que ya tienes | Descarga una sola opción |
|---|---|
| El juego limpio | `DeliriumPlus-SA-0.7.3-ModLoader-extras.rar` |
| ASI Loader y Mod Loader instalados y funcionando | `DeliriumPlus-SA-0.7.3-Solo-ModLoader.zip` |

La 0.7.3 se instala por extracción. Abre siempre el `gta_sa.exe` de tu juego. Esta edición está pensada para un jugador. Definitive Edition y los clientes multijugador quedan fuera del soporte.

## Primera instalación

1. Cierra GTA. Haz una copia de tus partidas y de la carpeta del juego. Comprueba que puedes escribir en ella.
2. Extrae **todo el contenido** de la descarga junto a `gta_sa.exe`. Debe quedar `modloader\SA Delirium\SA-Delirium.asi` a partir de esa carpeta. Evita `modloader\modloader` y la subcarpeta con el nombre del RAR.
3. Con GTA cerrado, ejecuta **Comprobar audio.cmd** una vez. Si detecta un problema, sigue las instrucciones de Dudas frecuentes antes de jugar.
4. Abre `gta_sa.exe`. Cuando se pida la fuente, selecciona **GTAIV.exe** de tu instalación completa de GTA IV para PC o una **ISO compatible de GTA IV para Xbox 360**. Espera al aviso de importación y cierra el juego.
5. Para jugar con la base, vuelve a abrir `gta_sa.exe`. Para añadir gráficos avanzados o Tiempo Bala, sigue el apartado siguiente antes de volver a abrirlo. Busca **Opciones → Delirium + Plus by AdriiSuizo**.

El RAR incluye Ultimate ASI Loader, Mod Loader, GInput, CLEO y CLEO+, SilentPatch, Framerate Vigilante, Widescreen Fix y modo ventana. El ZIP usa los cargadores que ya tengas. Ambos incluyen el trainer de Delirium y respetan un GInput externo. Evita duplicar estos componentes. Proper Fixes y UltimateFP son externos.

## Gráficos avanzados y Tiempo Bala

Este paso es opcional. Se hace una vez, con San Andreas cerrado. Los datos se generan en tu PC a partir de tus juegos.

| Opción del asistente | Qué tienes que seleccionar |
|---|---|
| 1 · Gráficos avanzados | El `GTAIV.exe` compatible de PC. Se preparan las 18 tablas para iluminación, nubes, agua y materiales. Esta opción requiere la edición de PC aunque hayas usado una ISO para la base. |
| 2 · Tiempo Bala | Tu ISO europea de **Total Overdose para PS2**, edición `SLES_534.92`. Se preparan 172 clips y se activa el modo completo. |
| 3 · Ambos | Los dos archivos anteriores, en ese orden. |

1. Para estos extras usa **Python 3.12 de 64 bits** con el lanzador `py`. Abre una terminal en la carpeta que contiene `gta_sa.exe` e instala los componentes del asistente con este comando.

   ```powershell
   py -3.12 -m pip install -r "DeliriumPlus\requirements.txt"
   ```

2. Haz doble clic en **Preparar extras.cmd**, elige 1, 2 o 3 y selecciona tus archivos. Espera a que termine. Solo el asistente necesita Python.
3. Abre el juego. En **Ajustes gráficos** puedes elegir el perfil Ligero. Para las acrobacias usa **Ajustes Delirium → Tiempo bala → completo** en tercera persona.

## Actualizar desde otra versión

1. Cierra el juego. Guarda fuera de la carpeta de GTA el mod antiguo, `DeliriumSA.ini` y `DeliriumSA-local-v3`. Así podrás volver atrás y la 0.7.3 generará sus ajustes y datos nuevos. Conserva las partidas.
2. Si tenías la edición directa, aparta también su `DeliriumSA.asi`, `sa_delirium_bootstrap.dll`, su variante `_avx2` e `IVDriverPose.asi` si existen. Comprueba la raíz, `scripts` y `plugins`. Respeta los archivos de otros mods.
3. Si ambos cargadores funcionan, usa el ZIP. Extrae todo, incluidos `DeliriumPlus` y `Preparar extras.cmd`. Ejecuta `Comprobar audio.cmd` y repite la importación y los extras que quieras. Reaplica tus preferencias desde el menú. Copiar un INI antiguo completo puede desactivar opciones nuevas.
4. Para volver atrás, restaura juntos el mod, sus ajustes y su caché de la copia anterior.

## Dudas frecuentes

**¿Tengo que cambiar el perfil para usar la optimización?** Se aplica automáticamente al usar los efectos correspondientes. Puedes conservar tus ajustes actuales.

**¿Se cierra al iniciar o cargar partida?** Con GTA cerrado, abre `Comprobar audio.cmd` junto a `gta_sa.exe`. Si indica **OK**, deja el audio como está. Este control detecta un fallo concreto del antiguo cargador `vorbisFile.dll` cuando le falta `vorbisHooked.dll`.

Si detecta ese fallo, selecciona el `vorbisFile.dll` original de tu propia copia limpia de **San Andreas** o el `vorbisHooked.dll` original de tu respaldo. Comprueba la ruta y escribe **SI** para confirmar. El comprobador compara la huella SHA-256 antes de copiar. Si no tienes el archivo, cancela y recupera los originales desde tu medio de instalación. Evita descargar DLL sueltas.

- Con el `winmm.dll` del RAR, la herramienta restaura `vorbisFile.dll` y guarda el cargador anterior como `vorbisFile.dll.antes-Delirium072.bak`.
- Si usas el cargador antiguo sin ese `winmm.dll`, conserva el cargador y repone únicamente el archivo que le falta.
- Ante una versión desconocida, la herramienta se detiene sin cambiarla. Para deshacer una reparación, cierra el juego y restaura tu copia de seguridad. Extraer los archivos por sí solo no repara una instalación dañada.

**¿Dónde está el instalador EXE?** Solo hay RAR y ZIP. El ASI lleva las utilidades internas que preparan los datos locales la primera vez. Puedes verlas en una carpeta `.Delirium-ModLoader-…`. No tienes que ejecutarlas a mano.

**¿Basta con copiar GTAIV.exe?** Hace falta la instalación de GTA IV con sus archivos. El selector usa el ejecutable para localizarla. La importación de esta versión se ha comprobado con GTA IV de Steam. La opción de Xbox 360 se conserva sin una nueva prueba de esa edición.

**¿Necesito Total Overdose para jugar?** Solo si quieres sus acrobacias. Puedes preparar gráficos sin instalar Tiempo Bala. Para añadirlo después, cierra GTA y usa la opción 2.

**¿Qué hago si falta una tabla o un banco?** Con GTA cerrado, repite el asistente. Si indica que hay archivos distintos o una caché dañada, guarda aparte `DeliriumSA-local-v3` y `DeliriumSA.ini` y repite la instalación desde el paso 3. No combines datos de dos versiones.

**¿Por qué no aparece el menú o se bloquea al cargar?** Comprueba primero que el juego limpio arranca, que usas la edición clásica 1.0 US compatible y que la ruta del paso 2 es correcta. Cierra otras instancias. Prueba sin otros mods y comprueba que solo hay una copia de cada cargador. Si sigue fallando, indica si ocurre al abrir, al iniciar partida o al cargar. Adjunta `SA-Delirium-ModLoader.log` y `modloader\modloader.log` si existen, ocultando tus rutas personales.

**¿El mando no responde?** GInput necesita XInput 1.3 de DirectX de 32 bits. Revisa que haya un solo gestor de mando. Si ya tenías GInput, tu configuración puede diferir de los controles predeterminados.

**¿Cómo lo quito?** Restaura tu copia limpia. Las carpetas compartidas pueden contener archivos de otros mods o del juego. Guarda tus partidas aparte.

Consulta `Documentacion` en la descarga para los créditos y licencias. El historial de créditos también recoge colaboraciones de ediciones anteriores.

## Qué cambia

- **Tiempo Bala** añade saltos en varias direcciones, rebote frontal, carrera lateral por la pared y salida acrobática del coche. También puedes rebotar en un coche parado. En el rebote frontal puedes impulsarte andando y mantener la cámara lenta hasta aterrizar.
- **Los gráficos** incorporan sombras en movimiento, luz solar, niebla suave y nubes volumétricas. El asfalto, el agua y la carrocería cambian con el clima.
- **El trainer** permite ajustar la hora minuto a minuto o acelerar el ciclo del día con el menú cerrado.

## Tiempo Bala

Entra en **Opciones → Delirium + Plus by AdriiSuizo → Ajustes Delirium**. Elige **Tiempo bala → completo** para las acrobacias, **solo salto** para el salto libre o **no** para desactivarlo. Puedes desactivar el efecto visual por separado. En **Ajustes gráficos** puedes elegir el perfil **Ligero** si necesitas más fluidez.

Prueba en modo libre y en tercera persona, con espacio para aterrizar. Las acrobacias completas requieren el banco de animaciones de Total Overdose PAL (PS2, SLES_534.92). Si usas UltimateFP, vuelve a tercera persona.

| Maniobra | Cómo hacerla |
|---|---|
| Salto libre | Con una pistola equipada, elige la dirección y pulsa salto. Mantén la mira para prolongar la cámara lenta. |
| Rebote frontal | Mira de frente a una pared, avanza recto y pulsa salto una vez. Evita la diagonal. |
| Carrera por la pared | Colócate paralelo al muro. Marca con claridad el lado del muro y pulsa salto una vez. |
| Salida acrobática | Al volante y en marcha, mantén **X** en teclado o **↑ de la cruceta** en mando. Cuando CJ se asome, sin soltar el botón, pulsa la tecla de salida del vehículo, normalmente **F** o **Y**. |

Si pulsas solo **F** o **Y**, CJ sale del vehículo de la forma habitual. Si CJ no se asoma, comprueba la velocidad, el espacio junto a la puerta y si otra función usa ese botón. Suelta el botón de preparación antes de confirmar para cancelar.

## Controles predeterminados

| Acción | Teclado y ratón | Mando Xbox |
|---|---|---|
| Entrar o salir de cobertura | B | RB |
| Cambiar de hombro al apuntar | 1 | Cruceta ← o → |
| Cambiar el zoom al apuntar en tercera persona | Rueda | Pulsar stick derecho |
| Acercar o alejar la cámara mientras apuntas | V | Select / Back |
| Abrir el trainer durante la partida | F7 | Cruceta ↓ + X |
| Elegir fila o cambiar opción | ↑ ↓ o ← → | Cruceta |
| Aplicar | Enter | A |
| Cerrar | Retroceso o F7 | B |

### Hora y timelapse

1. Abre el trainer y pulsa **↑** una vez para llegar a **Hora**.
2. Usa **+ / −** o **→ / ←** para ajustar un minuto. Mantén pulsado para repetir.
3. Pulsa **Enter** o **A** para iniciar el timelapse. Puedes cerrar el menú. Avanzan **20 minutos de juego por segundo** y las nubes acompañan al reloj.
4. Vuelve a **Hora** y pulsa **Enter** o **A** para recuperar el ritmo normal. Usa el ajuste de hora fuera de misiones.

## Créditos

Dirección e integración de **AdriiSuizo**. Pruebas de **Grifinn**. Desarrollo asistido por OpenAI Codex (GPT-6) y Claude. Gracias a PVCPC y colaboradores por Delirium Physics y a SuperSloppers por Large Steal Car 4. Los proyectos y componentes externos conservan sus propios créditos y licencias.
