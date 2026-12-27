# DeliriumPlus SA 0.8 · PC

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


**DeliriumPlus 0.8 · PC · Compilación del 24 de diciembre de 2026**

Cambios heredados de 0.7.5 FinalV5 (23 de diciembre)

- Delirium Icons by The Grifinn. En Sin color y Con color los iconos de la escopeta, la SPAS, la MP5 y la M4 siguen el modelo de cada arma en el HUD, la rueda y el inventario.
- La escopeta, la recortada y la SPAS aplican el daño de GTA SA por cada perdigón que alcanza un objeto o vehículo. El patrón de dispersión sigue siendo el de Delirium.
- El aviso de habilidad agrupa el texto, la barra y el signo bajo los indicadores de CJ.
- Al volante de un coche, usa la tecla de responder que muestra el juego (TAB por defecto). Puedes contestar en parado o hasta 14,4 km/h.
- Al apuntar con dos armas, cada brazo sigue la mira desde su hombro durante el paso lateral. La orden de correr al apuntar se aplica también a las armas dobles y a los arrojadizos.
- La recortada doble mantiene la mano izquierda en el arma durante la recarga. Al guardar la motosierra, la transición parte de la última postura dibujada. Al cambiar de arma, la orden de disparar aceptada por el juego tiene prioridad sobre la animación de sacar el arma.
- El juego prepara el contorno del icono del arma de gravedad durante la carga. Se separan las seis estrellas y se recuperan los símbolos de las barras al cambiar de resolución.
- Al desactivar el registro de sesión se evita también el muestreo de posturas para ese registro.
- En Rendimiento, Automático mide CPU y gráfica al cargar y conserva la última elección en el INI. Si prefieres un perfil fijo, selecciona Bajo, Medio o Alto y reinicia. Bajo reduce la resolución del sol y las sombras en movimiento y permite elegir pintura y volumen. La opción de gráficos sigue siendo independiente.

En las descargas de GitHub, la preparación inicial usa tu copia de GTA IV. Una vez terminada, el juego utiliza los datos preparados en tu equipo.

Conserva tus partidas y ajustes antes de actualizar. Usa una sola variante. No superpongas dos instalaciones.

## Ajustes heredados de 0.7.5

En una instalación nueva, **GTA SA Plus** conserva la conducción clásica, mejora las físicas y deja apagados los efectos gráficos costosos. **GTA IV** activa movimiento, combate, conducción y armas de IV. **Delirium** activa los extras. En General puedes modificar cada opción por separado. Reinicia si el menú lo indica.

En **Sangre y cortes**, activa **Katana MGR** y elige **Trama**, **Energía** u **Objetivo**. La guardia a dos manos se activa con Katana MGR. La guía se oculta detrás del cuerpo de CJ y Trama gana contraste al mirar al suelo. La mira de la motosierra tiene su propio interruptor. Al apuntar, mueve el ratón para mirar arriba o abajo. Usa Q/E o la cruceta para girar el plano. Mantén ataque y mueve el ratón en horizontal o usa el stick derecho. Suelta ataque para cortar. El recuadro identifica un blanco cercano. La distancia y la intersección de la hoja determinan el resultado.

**Rendimiento** se ajusta aparte. Automático toma el nivel más bajo entre RAM, CPU y GPU durante la carga. Bajo reduce la distancia de simulación y la cantidad simultánea de cuerpos, piezas y gotas. Los interruptores individuales se conservan.

## Settings carried over from 0.7.5

New installations start with **GTA SA Plus** for classic driving, improved physics and demanding visual effects off. **GTA IV** selects IV movement, combat, driving and weapons. **Delirium** enables the extras. You can change individual settings and restart when prompted.

In **Blood & blades**, turn on **Katana MGR** and select **Grid**, **Energy** or **Target**. Katana MGR enables the two-handed guard. The guide passes behind CJ and Grid gains contrast when looking down. Chainsaw aim has its own switch. Move the mouse to look up and down. Q/E and the D-pad rotate the plane. Hold attack and move the mouse sideways or use the right stick to turn the blade. Release attack to cut. The box indicates a nearby target. Range and blade intersection determine the result.

**Performance** is independent. Auto selects the lowest tier indicated by RAM, CPU and GPU at load time. Low reduces simulation distance and the number of active bodies, fragments and drops. Individual switches stay as set.

## Ajustes herdados da versão 0.7.5

Uma instalação nova começa com **GTA SA Plus**, direção clássica, física melhorada e efeitos gráficos pesados desligados. **GTA IV** ativa movimento, combate, direção e armas de IV. **Delirium** ativa os extras. Ajuste cada opção como preferir e reinicie quando o menu pedir.

Em **Sangue e cortes**, ative **Katana MGR** e escolha **Trama**, **Energia** ou **Alvo**. A guarda com as duas mãos acompanha a opção Katana MGR. A guia fica atrás do corpo de CJ e a Trama ganha contraste ao olhar para baixo. A mira da motosserra tem uma opção própria. Mova o mouse para olhar para cima ou para baixo. Use Q/E ou o direcional para girar o plano. Segure o ataque e mova o mouse na horizontal ou use o analógico direito. Solte o ataque para cortar. A caixa indica um alvo próximo. O resultado depende do alcance e da interseção da lâmina.

**Desempenho** é independente. Automático seleciona o menor nível indicado pela RAM, CPU e GPU durante o carregamento. Baixo reduz a distância de simulação e o número de corpos, fragmentos e gotas. As opções individuais são preservadas.
