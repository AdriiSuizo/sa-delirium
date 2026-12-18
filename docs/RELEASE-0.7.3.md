# DeliriumPlus SA 0.7.3 · PC

**Español** · **English** · **Português**

## Español

Al disparar, los brazos de CJ y el arma hacen el retroceso completo de GTA IV con todas las armas, también en los saltos de Tiempo Bala. En Tiempo Bala las armas de CJ disparan más despacio, acorde con la cámara lenta, y los peatones heridos apenas se aceleran. Cuando muchos peatones y coches chocan a la vez, el juego mantiene mejor la fluidez.

En los choques con muchos coches y peatones, la física necesita cerca de la mitad de tiempo de cálculo. Se mantienen los efectos del perfil completo y la distancia de dibujo. La mejora depende del equipo.

En Tiempo Bala las armas mantienen su fogonazo y su sonido. Al apuntar, la cámara se coloca sobre el hombro a la misma distancia que en GTA IV. El botón de cámara permite alejarla. Los brazos de CJ ya no tiemblan al apuntar. La luz del sol ya no marca los triángulos en los brazos y el torso de CJ. CJ puede rebotar en coches parados, y para saltar de un coche en marcha basta con llevar un arma de fuego dentro. Con mando de Xbox vuelve a poder asomarse del coche. También se han corregido la cadencia del AK y el M4, el chorro del lanzallamas, un cierre al recargar la escopeta y otro al reaparecer.

Se ha optimizado el renderizado de la carretera, las nubes y el suavizado de bordes. Se mantienen los efectos del perfil completo y la distancia de dibujo. La mejora de rendimiento depende del equipo.

Prueba el rebote en pared y la salida acrobática en marcha, recorre Los Santos bajo la lluvia o acelera la puesta de sol desde **F7 → Hora → Enter**. Vuelve a pulsar Enter en esa opción para detener el timelapse.

CJ vuelve a apuntar al alejarse de una pared. En la carrera lateral de Tiempo Bala, el codo de apoyo queda menos elevado con el AK y el M4. También hemos revisado la animación de la escopeta, el apoyo del RPG en el hombro y el salto normal.

Las marcas de impacto se mantienen visibles al mover la cámara. Los peatones pueden empujar puertas abiertas de coches aparcados y vacíos. Si CJ se prende fuego, puede empezar a levantarse tras tres segundos. Mientras arde sigue recibiendo daño.

Optimizamos las sombras móviles, el relieve del asfalto seco, la niebla y las nubes. La distancia de dibujo y el perfil gráfico que tengas seleccionado se mantienen.

### Elige una descarga

- **GTA San Andreas clásico 1.0 US limpio** → `DeliriumPlus-SA-0.7.3-ModLoader-extras.rar`.
- **Ya tienes ASI Loader y Mod Loader** → `DeliriumPlus-SA-0.7.3-Solo-ModLoader.zip`.

Extrae una sola descarga junto a `gta_sa.exe`. Con el juego cerrado, ejecuta **Comprobar audio.cmd** una vez. Si detecta el cargador antiguo incompleto, elige la biblioteca original de tu copia de San Andreas y confirma la reparación. Si indica **OK**, no necesitas cambiar nada. Abre el juego y selecciona tu copia compatible de GTA IV. Cuando termine la importación, cierra y vuelve a abrir el juego. La instalación se hace por extracción. Se ha retirado el instalador EXE.

Los extras se preparan con el juego cerrado desde `Preparar extras.cmd`. Los gráficos avanzados usan GTA IV de PC y Tiempo Bala usa una ISO propia de Total Overdose PAL de PS2, SLES_534.92. Para este paso necesitas Python 3.12 de 64 bits y los componentes indicados en la guía.

Si actualizas, guarda antes tu mod anterior, la configuración y los datos locales. Consulta la [guía completa](https://github.com/AdriiSuizo/sa-delirium/blob/main/docs/GUIA.es.md) para la instalación, los controles y las preguntas frecuentes. En el [historial](https://github.com/AdriiSuizo/sa-delirium/blob/main/CHANGELOG.md) encontrarás los cambios de esta versión. Cada descarga incluye **LEEME.md**.

### ¿Pierdes muchos FPS con la luz solar?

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

## English

When CJ fires, his arms and the weapon show the full GTA IV recoil with every gun, also during Bullet Time dives. In Bullet Time CJ's weapons fire more slowly, in step with the slow motion, and wounded pedestrians barely speed up. When many pedestrians and cars crash at once, the game stays smoother.

In crashes with many cars and pedestrians, the physics needs about half the computing time. The effects of the full profile and the draw distance are kept. The gain depends on your PC.

In Bullet Time the weapons keep their muzzle flash and their sound. When aiming, the camera sits over the shoulder at the same distance as in GTA IV. The camera button moves it farther away. CJ's arms no longer shake while aiming. Sunlight no longer shows the triangles on CJ's arms and torso. CJ can bounce off parked cars, and to jump out of a moving car it is enough to carry a firearm inside. With an Xbox controller he can lean out of the car again. Also fixed: the fire rate of the AK and the M4, the flamethrower stream, a crash when reloading the shotgun and another when respawning.

Rendering of the road, the clouds and the edge smoothing has been optimised. The effects of the full profile and the draw distance are kept. The performance gain depends on your PC.

Try the wall bounce and the stunt exit from a moving car, cross Los Santos in the rain or speed up the sunset from **F7 → Hora → Enter**. Press Enter on that row again to stop the timelapse.

CJ aims again when he moves away from a wall. In the Bullet Time wall run, the supporting elbow sits lower with the AK and the M4. We also reviewed the shotgun animation, the RPG resting on the shoulder and the normal jump.

Impact marks stay visible when you move the camera. Pedestrians can push open doors of parked, empty cars. If CJ catches fire, he can start getting up after three seconds. He keeps taking damage while he burns.

We optimised moving shadows, dry asphalt relief, fog and clouds. The draw distance and the graphics profile you have selected are kept.

### Pick one download

- **Clean classic GTA San Andreas 1.0 US** → `DeliriumPlus-SA-0.7.3-ModLoader-extras.rar`.
- **You already have ASI Loader and Mod Loader** → `DeliriumPlus-SA-0.7.3-Solo-ModLoader.zip`.

Extract a single download next to `gta_sa.exe`. With the game closed, run **Comprobar audio.cmd** (the audio check) once. If it detects the old loader incomplete, choose the original library from your copy of San Andreas and confirm the repair. If it says **OK**, you do not need to change anything. Start the game and select your compatible copy of GTA IV. When the import finishes, close the game and start it again. Installation is by extraction. The EXE installer has been removed.

The extras are prepared with the game closed from `Preparar extras.cmd` (the extras wizard). Advanced graphics use GTA IV for PC and Bullet Time uses your own Total Overdose PAL ISO for PS2, SLES_534.92. This step needs 64-bit Python 3.12 and the components listed in the guide.

If you are updating, first set aside your previous mod, its settings and its local data. See the [full guide](https://github.com/AdriiSuizo/sa-delirium/blob/main/docs/GUIDE.en.md) for installation, controls and FAQ. The [changelog](https://github.com/AdriiSuizo/sa-delirium/blob/main/CHANGELOG.md) (in Spanish) lists the changes of this version. Each download includes **LEEME.md**.

### Losing a lot of FPS with sunlight?

You can lighten the profile without removing the sun or the shadows. Close the game and keep a copy of `DeliriumSA.ini`, next to `gta_sa.exe`. In the existing `[Visuals]` section, change these lines without duplicating them.

```ini
Profile=3
Sunlight=1
EdgeDetail=0
RoadRelief=0
RoadSSR=0
VolumeClouds=0
```

This optional setting lowers edge detail and switches off road relief, screen-space reflections on the road and volumetric clouds. To go back to the previous profile, restore your copy with the game closed.

## Português

Ao atirar, os braços de CJ e a arma fazem o recuo completo de GTA IV com todas as armas, também nos saltos do Bullet Time. No Bullet Time as armas de CJ atiram mais devagar, de acordo com a câmera lenta, e os pedestres feridos quase não aceleram. Quando muitos pedestres e carros batem ao mesmo tempo, o jogo mantém melhor a fluidez.

Nas batidas com muitos carros e pedestres, a física precisa de cerca da metade do tempo de cálculo. Os efeitos do perfil completo e a distância de desenho são mantidos. A melhora depende do seu PC.

No Bullet Time as armas mantêm o clarão e o som. Ao mirar, a câmera fica sobre o ombro na mesma distância de GTA IV. O botão de câmera permite afastá-la. Os braços de CJ não tremem mais ao mirar. A luz do sol não marca mais os triângulos nos braços e no torso de CJ. CJ pode rebater em carros parados, e para saltar de um carro em movimento basta levar uma arma de fogo dentro. Com o controle de Xbox ele volta a poder se inclinar para fora do carro. Também foram corrigidos a cadência da AK e da M4, o jato do lança-chamas, um fechamento ao recarregar a escopeta e outro ao reaparecer.

A renderização da estrada, das nuvens e da suavização de bordas foi otimizada. Os efeitos do perfil completo e a distância de desenho são mantidos. A melhora de desempenho depende do seu PC.

Experimente o rebote na parede e a saída acrobática em movimento, percorra Los Santos na chuva ou acelere o pôr do sol com **F7 → Hora → Enter**. Aperte Enter de novo nessa opção para parar o timelapse.

CJ volta a mirar ao se afastar de uma parede. Na corrida lateral do Bullet Time, o cotovelo de apoio fica menos elevado com a AK e a M4. Também revisamos a animação da escopeta, o apoio do RPG no ombro e o pulo normal.

As marcas de impacto continuam visíveis ao mover a câmera. Os pedestres podem empurrar portas abertas de carros estacionados e vazios. Se CJ pegar fogo, ele pode começar a se levantar depois de três segundos. Enquanto queima, ele continua recebendo dano.

Otimizamos as sombras móveis, o relevo do asfalto seco, a névoa e as nuvens. A distância de desenho e o perfil gráfico que você selecionou são mantidos.

### Escolha um download

- **GTA San Andreas clássico 1.0 US limpo** → `DeliriumPlus-SA-0.7.3-ModLoader-extras.rar`.
- **Você já tem ASI Loader e Mod Loader** → `DeliriumPlus-SA-0.7.3-Solo-ModLoader.zip`.

Extraia um único download ao lado de `gta_sa.exe`. Com o jogo fechado, execute **Comprobar audio.cmd** (a verificação de áudio) uma vez. Se ele detectar o carregador antigo incompleto, escolha a biblioteca original da sua cópia de San Andreas e confirme o reparo. Se indicar **OK**, você não precisa mudar nada. Abra o jogo e selecione a sua cópia compatível de GTA IV. Quando a importação terminar, feche e abra o jogo de novo. A instalação é feita por extração. O instalador EXE foi retirado.

Os extras são preparados com o jogo fechado pelo `Preparar extras.cmd` (o assistente dos extras). Os gráficos avançados usam o GTA IV de PC e o Bullet Time usa a sua própria ISO de Total Overdose PAL de PS2, SLES_534.92. Para este passo você precisa do Python 3.12 de 64 bits e dos componentes indicados no guia.

Se você está atualizando, guarde antes o seu mod anterior, a configuração e os dados locais. Consulte o [guia completo](https://github.com/AdriiSuizo/sa-delirium/blob/main/docs/GUIA.pt.md) para a instalação, os controles e as dúvidas frequentes. No [histórico](https://github.com/AdriiSuizo/sa-delirium/blob/main/CHANGELOG.md) (em espanhol) estão as mudanças desta versão. Cada download inclui **LEEME.md**.

### Perde muitos FPS com a luz solar?

Você pode aliviar o perfil sem tirar o sol nem as sombras. Feche o jogo e guarde uma cópia de `DeliriumSA.ini`, ao lado de `gta_sa.exe`. Na seção existente `[Visuals]`, mude estas linhas sem duplicá-las.

```ini
Profile=3
Sunlight=1
EdgeDetail=0
RoadRelief=0
RoadSSR=0
VolumeClouds=0
```

Com este ajuste opcional o detalhe das bordas diminui e são desativados o relevo da estrada, os reflexos em espaço de tela da pista e as nuvens volumétricas. Para voltar ao perfil anterior, restaure a sua cópia com o jogo fechado.

## Código fuente · Source code · Código-fonte

`DeliriumPlus-SA-0.7.3-Source.zip` contiene las fuentes de PC de esta versión y cómo compilarlas (`docs/COMPILAR-0.7.3.md`). `SHA256SUMS.txt` permite comprobar las descargas.

`DeliriumPlus-SA-0.7.3-Source.zip` holds the PC source of this version and how to build it (`docs/COMPILAR-0.7.3.md`, in Spanish). `SHA256SUMS.txt` lets you verify the downloads.

`DeliriumPlus-SA-0.7.3-Source.zip` contém o código-fonte de PC desta versão e como compilá-lo (`docs/COMPILAR-0.7.3.md`, em espanhol). `SHA256SUMS.txt` permite verificar os downloads.
