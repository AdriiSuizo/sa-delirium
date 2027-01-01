# DeliriumPlus SA 0.8.2 · PC

## 0.8.2 PC · RF

- **Portal Gun.** Abre un portal en la calzada y otro bajo el puente de Grove Street para caer en bucle y ganar velocidad. También puedes cruzar a pie o en coche. Para entrar con un vehículo, usa el tamaño grande y coloca el borde inferior a ras de suelo.
- **Gravity Gun.** Sujeta un objeto o un peatón y pásalo al otro lado. Su silueta sigue visible a través del portal.
- **Vehículos y caídas.** CJ puede romper la ventanilla de un coche cerrado, hacer el puente y arrancar. Si lo sacan del asiento, cae con físicas y recupera el control al levantarse. Las caídas altas y las rodadas cortas tienen transiciones distintas.
- **Combate.** Se han revisado los agarres, las coberturas en vehículos, el salto de vallas, las granadas y las cámaras de la M4 y del francotirador. Los fogonazos siguen la boca del cañón al saltar en Tiempo Bala y distinguen qué mano dispara con armas dobles.

**Para actualizar desde 0.8, 0.8.1 o una revisión anterior de 0.8.2** con los datos de GTA IV ya preparados, cierra el juego. Del ZIP **Solo-ModLoader**, sustituye `modloader/SA Delirium/SA-Delirium.asi` y copia `Umbral.pcm` junto a `gta_sa.exe` para el sonido de los portales. Conserva tu INI, tus partidas y los datos locales.

**Para probar la Portal Gun**, activa **Opciones → Delirium → Armas → Pistola de gravedad** y reinicia el juego. A pie y fuera de misión, pulsa **P**. Apunta con el botón derecho, dispara con el izquierdo y cambia de color con **R**. **N** cambia el tamaño y **U** cierra ambos portales.

**Con mando Xbox**, abre el trainer con **cruceta abajo + X** y selecciona Portal Gun en Cosas graciosas. Usa **LT** para apuntar, **RT** para disparar y un toque de **LB** para cambiar de color. **LT + cruceta arriba** cambia el tamaño. Para cerrar ambos portales, suelta los gatillos y toca la cruceta abajo.

**Otros controles**

- **J** coloca el portal morado y **L** el azul. En mando, mantén **LT** y pulsa izquierda o derecha en la cruceta. El cambio a tamaño grande requiere espacio para los dos portales.
- **K** equipa la Gravity Gun. Mantén el botón izquierdo para sujetar la carga y mueve la rueda para ajustar la distancia. Para lanzarla, mantén también el derecho y suéltalo.
- Con un arma de fuego compatible, **Shift** sin apuntar da un salto normal. Al apuntar, **Espacio** rueda en la dirección de **WASD** y **Shift** ejecuta el salto especial si tienes activo Tiempo Bala en **Opciones → Delirium → Combate**.

**Límites conocidos.** En algunos cruces en coche puede aparecer una franja oscura junto al aro morado. La base de las cajas puede verse demasiado oscura y parte de la Portal Gun puede quedar bajo el suelo cuando CJ cae. Durante las pruebas se observaron pausas aisladas de causa aún desconocida.

## 0.8.1 PC

- Tiempo Bala permite apuntar y disparar tras el apoyo frontal sin la ISO de Total Overdose. Disparar o saltar con teclado ya no activa la caída voluntaria. B sigue disponible para dejarse caer.
- Los brazos conservan el agarre del arma respecto al torso en el aire. La cámara deja sitio para la mira al separarse de la pared.
- En pausa, abre **Opciones → Delirium → Cámara de GTA IV → Sensibilidad**. Ajusta **General** y luego **Apuntar a pie**. Cada cámara multiplica el valor general. Por ejemplo, 150 % y 80 % dan 120 %. Todo empieza al 100 %. Los ajustes de ratón y mando en primera persona siguen disponibles.
- Se omite la unión de la muñeca si falta la textura o el estado de dibujo es inválido al cargar una partida con rifle.
- Para actualizar desde 0.8 sustituye solo `modloader/SA Delirium/SA-Delirium.asi` con el juego cerrado. Conserva tu INI y los datos locales. No superpongas dos paquetes de complementos.

## 0.8 PC · R8 · Cámara en primera persona y volante

- Tiempo bala en modo Completo permite saltar contra paredes sin la ISO de Total Overdose. CJ usa una postura calculada por el mod cuando faltan las animaciones opcionales.

- Copiar la carpeta junto a `gta_sa.exe` es suficiente. La edición pública abre el selector de Windows para elegir GTAIV.exe o la ISO solo si faltan los datos.

- Al abrir la puerta, sentarse, pasar al volante desde el lado del pasajero y salir, la vista sigue la cabeza de CJ. Puedes mirar alrededor mientras entras.
- Los agarres de las manos y el volante comparten la posición visual de la carrocería y la suspensión.

Para actualizar desde R7 en PC, cierra el juego y sustituye solo `modloader/SA Delirium/SA-Delirium.asi`. Conserva tus ajustes, partidas y datos locales de GTA IV.

## 0.8 PC · Revisión de la R7 · Heridas de bala

- El recorte de la pintura sigue el de la chapa. Los ocupantes heredan el movimiento del coche y buscan sitio libre para levantarse. El tráfico normal calcula la frenada ante los restos.
- En una salida en marcha, la animación de IV se adapta al ancho de la puerta antes de pasar a la física.
- Al saltar de un coche en Tiempo bala, la cámara deja libre la mira durante el vuelo y sigue a CJ al rodar, incluso sin las animaciones opcionales. Al salir normalmente, CJ se levanta una sola vez tras rodar.
- En primera persona a pie, al superar 75° el cuerpo sigue la cámara. Los reflejos conservan la cabeza de CJ.
- El trainer guarda la Gravity Gun antes de entregar un pack de armas. Las heridas de bala siguen la piel al correr y solo aparecen en CJ si el impacto le quita vida. Los disparos absorbidos por el chaleco ya no muestran una marca fugaz.
- En equipos con memoria disponible se amplía el presupuesto de carga de texturas y modelos de 50 a 128 MiB. Para conservar el valor del juego usa `StreamingMB=0` en `[DeliriumSA]`. Se respetan los límites ya modificados.

## 0.8 — PC · 24 de diciembre de 2026
- Gravity Gun: imán rojo progresivo con fuerza y velocidad de aproximación diferenciadas según categoría y masa.
- Objetos móviles y rompibles elegibles; protege elementos fijos, pickups, objetos de misión y escenas.
- Cúmulo por contacto en hasta tres capas, soporte elipsoidal, compensación de gravedad nativa de SA (20 m/s²) y de ragdolls (9,81 m/s²), presión magnética suave y deslizamiento tangencial cuando hay bloqueo bajo el núcleo. Sin casillas ni posiciones fijas.
- Impulso al lanzar para todos los miembros conectados, incluidas las capas exteriores y piezas de peatones y vehículos cortadas con katana.
- Conserva las demás funciones y compatibilidad de 0.7.5 FinalV5. Android no se modifica.


## Ajustes heredados de 0.7.5

En una instalación nueva, **GTA SA Plus** conserva la conducción clásica, mejora las físicas y deja apagados los efectos gráficos costosos. **GTA IV** activa movimiento, combate, conducción y armas de IV. **Delirium** activa los extras. En General puedes modificar cada opción por separado. Reinicia si el menú lo indica.

En **Sangre y cortes**, activa **Katana MGR** y elige **Trama**, **Energía** u **Objetivo**. La guardia a dos manos se activa con Katana MGR. La guía se oculta detrás del cuerpo de CJ y Trama gana contraste al mirar al suelo. La mira de la motosierra tiene su propio interruptor. Al apuntar, mueve el ratón para mirar arriba o abajo. Usa Q/E o la cruceta para girar el plano. Mantén ataque y mueve el ratón en horizontal o usa el stick derecho. Suelta ataque para cortar. El recuadro identifica un blanco cercano. La distancia y la intersección de la hoja determinan el resultado.

**Rendimiento** se ajusta aparte. Automático toma el nivel más bajo entre RAM, CPU y GPU durante la carga. Bajo reduce la distancia de simulación y la cantidad simultánea de cuerpos, piezas y gotas. Los interruptores individuales se conservan.


**PC 1.0 US** · San Andreas de Steam no es compatible. San Andreas on Steam is unsupported. A edição Steam de San Andreas não é suportada.

Extrae el contenido junto a `gta_sa.exe`. No hay instalador. Si faltan los datos de GTA IV, el juego se cierra al arrancar y Windows abre directamente el selector de archivos. Elige `GTAIV.exe` o una ISO compatible de Xbox 360 de tu copia legal. Vuelve a abrir SA cuando acabe la importación. Si cancelas, SA queda cerrado. Al actualizar conserva `DeliriumSA.ini`, tus partidas y `DeliriumPlus-Guardados`. Los datos sustituidos se guardan en `Delirium-anterior`.

Para GTA San Andreas clásico 1.0 US en Windows. Conserva una copia de tus partidas, DeliriumSA.ini y DeliriumPlus-Guardados antes de actualizar. Instala con el juego cerrado en una carpeta donde puedas escribir.

## Copiar los archivos

El RAR con extras incluye los complementos de la edición completa, entre ellos Mod Loader, GInput para Xbox, SilentPatch, Widescreen Fix, modo ventana, Framerate Vigilante y CLEO. El ZIP Solo ModLoader requiere tener ya ASI Loader y Mod Loader. Elige un solo paquete. Extrae el contenido junto a gta_sa.exe. Comprueba que modloader y DeliriumPlus están a su lado. Usa Comprobar audio.cmd con el juego cerrado si tienes problemas de sonido.

Al arrancar, elige el GTAIV.exe de tu instalación legal de GTA IV para PC o la ISO compatible de tu copia europea de Xbox 360. Conserva el resto de los archivos junto al ejecutable de IV. Los datos se preparan localmente. Si cancelas o el origen no es válido, se muestra un aviso y se cierra SA. Vuelve a iniciar SA cuando termine la preparación. Se recomienda el origen PC para los modelos de armas.

En Pausa → Opciones → Delirium → Combate, elige Tiempo bala → Completo para saltar contra paredes. Acércate a una pared despejada, dirige a CJ hacia ella o en paralelo y pulsa salto hacia la pared. Solo salto conserva la cámara lenta sin rebotes. No necesitas Total Overdose. Si ya importaste tus animaciones PAL, el juego las usa automáticamente. Solo para importar esas animaciones opcionales, con SA cerrado, usa `Preparar extras.cmd` con tu ISO PAL de PS2 (SLES_534.92), Python 3.12 x64 y los paquetes de `DeliriumPlus/requirements.txt`.

Al actualizar desde 0.7.3, conserva el INI y las partidas en su sitio. Sustituye los archivos del mod sin borrar la carpeta de guardados. Si el primer inicio pide otra importación, elige tu fuente de nuevo. No mezcles datos PC y consola. Para volver a una versión anterior restaura también las fichas de inventario anteriores.

## Guía de juego

| Acción | Teclado y ratón | Xbox |
|---|---|---|
| Abrir trainer | F7 | Cruceta abajo + X |
| Abrir grupo o aplicar | Intro | A |
| Cambiar fila o variante | Flechas | Cruceta |
| Volver | Retroceso | B |
| Rueda de armas | Mantén Tab y mueve el ratón | Mantén LB y mueve el stick derecho |
| Otra arma del grupo | Ruleta | Cruceta izquierda o derecha |
| Elegir o cancelar | Suelta Tab o pulsa Esc | Suelta LB o pulsa B |
| Cámara | V | Back |
| Cobertura | B | RB |
| Cambiar de hombro | 1 | Cruceta izquierda o derecha |

Prueba en modo libre y a pie. En F7 cada grupo muestra cuántas opciones contiene. En Armas, elige con izquierda o derecha los packs 4, 5 y 6 para cuchillo, katana y motosierra. En Cosas graciosas puedes activar la Gravity Gun. En Vehículo, clima y hora selecciona Hora y confirma para alternar el tiempo rápido. En Viajar elige el destino antes de confirmar.

Con katana o motosierra apunta a un peatón compatible cercano, mantén ataque, orienta el plano con el ratón o el stick derecho y suelta ataque. La distancia máxima es de cuatro metros y una superficie interpuesta bloquea el corte. Las posturas y objetivos compatibles son limitados.

Con el francotirador, acerca la vista con la ruleta. La lente amplía el centro y la viñeta oscurece los bordes. El perfil gráfico Original desactiva ambos efectos. Consulta los ajustes de Delirium desde Pausa → Opciones. Para Tiempo Bala prueba una pistola en tercera persona, dirige el movimiento y pulsa salto. Mantén la mira para prolongar la cámara lenta. En el aire, mueve la mira como a pie. La cámara se balancea un poco sin desviarte la puntería.

### Para probar en modo libre

- **Puño y última arma.** A pie, sin apuntar, toca Tab o LB para sacar el puño vacío. Otro toque recupera el arma anterior, incluido el puño americano. Mantén pulsado para abrir la rueda.
- **Iconos.** En Ajustes de Delirium → Armas → Iconos de armas, elige Original, Sin color o Con color. Las dos colecciones de The Grifinn se aplican al HUD y a la rueda. El diseño del HUD se cambia por separado.
- **Postura y efectos.** En CJ puedes cambiar el agarre del AK, los subfusiles y el RPG. En General puedes cambiar por separado el sonido y el fundido de la rueda, y la luz y sombra del arma. La proyección de la sombra requiere sombras móviles.

- **Trainer**. En Ajustes de Delirium → General puedes activar o desactivar el menú. Al desactivarlo dejan de funcionar F7 y el acceso con mando. Puedes volver a activarlo desde la pausa.
- **Garaje**. A pie, abre F7 → Vehículo, clima y hora → Vehículo. Cambia de categoría con ← y →, de modelo con ↑ y ↓ y confirma con Intro. El color puede variar al aparecer.
- **Corte**. Con la katana o motosierra, mantén el botón derecho. Mueve el ratón para mirar. Q y E giran el plano. Mantén el botón central para desplazar el punto de corte. Mantén el botón izquierdo para orientar el filo y suéltalo para cortar. Suelta el derecho para recuperar la velocidad normal.
- **Gravity Gun**. En F7 → Cosas graciosas, actívala. Apunta con el botón derecho. Q alterna entre rayo y onda. En modo rayo mantén el izquierdo para sujetar. Con una carga, pulsa U o RB una vez para atraer objetos cercanos y otra para desactivar la atracción. Se restablece al soltar. En el aire, B activa la caída física. Con el arma baja, toca Tab para guardarla o recuperarla.
- **Salida acrobática**. Al volante de un automóvil normal (incluidos deportivos, berlinas y furgonetas), circula entre 57 y 127 km/h. En moto, ve hacia delante desde 48 km/h sin pasajero. Busca una recta despejada fuera de misión y deja de apuntar y disparar. El Sultan se probó a 70 km/h. Estos límites son para la acrobacia, no para la salida normal. Mantén Q para asomarte y pulsa E para saltar. Para cancelar, suelta Q antes de pulsar E.
