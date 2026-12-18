# DeliriumPlus SA 0.7.3 · PC

Al disparar, los brazos de CJ y el arma hacen el retroceso completo de GTA IV con todas las armas, también en los saltos de Tiempo Bala. En Tiempo Bala las armas de CJ disparan más despacio, acorde con la cámara lenta, y los peatones heridos apenas se aceleran. Cuando muchos peatones y coches chocan a la vez, el juego mantiene mejor la fluidez.

En los choques con muchos coches y peatones, la física necesita cerca de la mitad de tiempo de cálculo. Se mantienen los efectos del perfil completo y la distancia de dibujo. La mejora depende del equipo.

En Tiempo Bala las armas mantienen su fogonazo y su sonido. Al apuntar, la cámara se coloca sobre el hombro a la misma distancia que en GTA IV. El botón de cámara permite alejarla. Los brazos de CJ ya no tiemblan al apuntar. La luz del sol ya no marca los triángulos en los brazos y el torso de CJ. CJ puede rebotar en coches parados, y para saltar de un coche en marcha basta con llevar un arma de fuego dentro. Con mando de Xbox vuelve a poder asomarse del coche. También se han corregido la cadencia del AK y el M4, el chorro del lanzallamas, un cierre al recargar la escopeta y otro al reaparecer.

Se ha optimizado el renderizado de la carretera, las nubes y el suavizado de bordes. Se mantienen los efectos del perfil completo y la distancia de dibujo. La mejora de rendimiento depende del equipo.

Prueba el rebote en pared y la salida acrobática en marcha, recorre Los Santos bajo la lluvia o acelera la puesta de sol desde **F7 → Hora → Enter**. Vuelve a pulsar Enter en esa opción para detener el timelapse.

CJ vuelve a apuntar al alejarse de una pared. En la carrera lateral de Tiempo Bala, el codo de apoyo queda menos elevado con el AK y el M4. También hemos revisado la animación de la escopeta, el apoyo del RPG en el hombro y el salto normal.

Las marcas de impacto se mantienen visibles al mover la cámara. Los peatones pueden empujar puertas abiertas de coches aparcados y vacíos. Si CJ se prende fuego, puede empezar a levantarse tras tres segundos. Mientras arde sigue recibiendo daño.

Optimizamos las sombras móviles, el relieve del asfalto seco, la niebla y las nubes. La distancia de dibujo y el perfil gráfico que tengas seleccionado se mantienen.

## Elige una descarga

- **GTA San Andreas clásico 1.0 US limpio** → `DeliriumPlus-SA-0.7.3-ModLoader-extras.rar`.
- **Ya tienes ASI Loader y Mod Loader** → `DeliriumPlus-SA-0.7.3-Solo-ModLoader.zip`.

Extrae una sola descarga junto a `gta_sa.exe`. Con el juego cerrado, ejecuta **Comprobar audio.cmd** una vez. Si detecta el cargador antiguo incompleto, elige la biblioteca original de tu copia de San Andreas y confirma la reparación. Si indica **OK**, no necesitas cambiar nada. Abre el juego y selecciona tu copia compatible de GTA IV. Cuando termine la importación, cierra y vuelve a abrir el juego. La instalación se hace por extracción. Se ha retirado el instalador EXE.

Los extras se preparan con el juego cerrado desde `Preparar extras.cmd`. Los gráficos avanzados usan GTA IV de PC y Tiempo Bala usa una ISO propia de Total Overdose PAL de PS2, SLES_534.92. Para este paso necesitas Python 3.12 de 64 bits y los componentes indicados en el README.

Si actualizas, guarda antes tu mod anterior, la configuración y los datos locales. Consulta **README.md** para la instalación, los controles y las preguntas frecuentes. En **CHANGELOG.md** encontrarás los cambios de esta versión. Cada descarga incluye **LEEME.md**.

## ¿Pierdes muchos FPS con la luz solar?

Puedes aligerar el perfil sin quitar el sol ni las sombras. Cierra el juego y guarda una copia de `DeliriumSA.ini`, junto a `gta_sa.exe`. En la sección existente `[Visuals]`, cambia estas líneas sin duplicarlas.

```ini
Profile=3
Sunlight=1
EdgeDetail=0
RoadRelief=0
RoadSSR=0
VolumeClouds=0
```

Con este ajuste opcional baja el detalle de los bordes y se desactivan el relieve de la carretera, los reflejos en espacio de pantalla de la calzada y las nubes volumétricas. Para volver al perfil anterior, restaura tu copia con el juego cerrado.
