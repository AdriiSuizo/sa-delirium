# DeliriumPlus SA 0.8.1 · PC

<p align="center">
  <img src="docs/media/deliriumplus-readme.gif" alt="DeliriumPlus SA" width="816">
</p>

<p align="center">
  <a href="#español"><b>Español</b></a> · <a href="#english"><b>English</b></a> · <a href="#português"><b>Português</b></a>
</p>

**ES** · Físicas, combate y animaciones inspirados en GTA IV para **GTA San Andreas clásico de PC**. Los cuerpos reaccionan a golpes, disparos y atropellos, CJ apunta, se cubre y siente el retroceso de cada arma, y el Tiempo Bala añade saltos y acrobacias a cámara lenta.

**EN** · GTA IV-inspired physics, combat and animations for **classic GTA San Andreas on PC**. Bodies react to punches, gunshots and car hits, CJ aims, takes cover and feels the recoil of every weapon, and Bullet Time adds slow-motion dives and stunts.

**PT** · Físicas, combate e animações inspirados em GTA IV para o **GTA San Andreas clássico de PC**. Os corpos reagem a socos, tiros e atropelamentos, CJ mira, usa cobertura e sente o recuo de cada arma, e o Bullet Time adiciona saltos e acrobacias em câmera lenta.

<p align="center">
  <img src="docs/media/deliriumplus-highlights.gif" alt="DeliriumPlus SA en acción / in action / em ação" width="640">
</p>

<p align="center">
  <b><a href="https://github.com/AdriiSuizo/sa-delirium/releases/tag/v0.8.1">Descargar · Download · Baixar — DeliriumPlus SA 0.8.1</a></b>
</p>

**PC · 1.0 US · Windows** · Elige una descarga para jugar · Pick one download to play · Escolha um pacote para jogar

| Español | English | Português | Archivo · File · Arquivo |
|---|---|---|---|
| Juego limpio | Clean game | Jogo limpo | [DeliriumPlus-SA-0.8.1-ModLoader-extras.rar](https://github.com/AdriiSuizo/sa-delirium/releases/download/v0.8.1/DeliriumPlus-SA-0.8.1-ModLoader-extras.rar) |
| Ya tengo ASI Loader y Mod Loader | ASI Loader and Mod Loader installed | Já tenho ASI Loader e Mod Loader | [DeliriumPlus-SA-0.8.1-Solo-ModLoader.zip](https://github.com/AdriiSuizo/sa-delirium/releases/download/v0.8.1/DeliriumPlus-SA-0.8.1-Solo-ModLoader.zip) |

[SHA256SUMS.txt](https://github.com/AdriiSuizo/sa-delirium/releases/download/v0.8.1/SHA256SUMS.txt)

**Código fuente · Source code · Código-fonte** — [DeliriumPlus-SA-0.8.1-Source.zip](https://github.com/AdriiSuizo/sa-delirium/releases/download/v0.8.1/DeliriumPlus-SA-0.8.1-Source.zip)

- ES · Usa el ZIP de arriba para obtener las fuentes de 0.8.1. Los archivos automáticos de GitHub corresponden al repositorio histórico.
- EN · Use the ZIP above for the 0.8.1 sources. GitHub’s automatic archives contain the historical repository.
- PT · Use o ZIP acima para obter o código da 0.8.1. Os arquivos automáticos do GitHub contêm o repositório histórico.

---

## Español

### 0.8.1

- Tiempo Bala permite apuntar y disparar tras el apoyo frontal sin la ISO de Total Overdose. Disparar o saltar con teclado ya no activa la caída voluntaria. B sigue disponible para dejarse caer.
- Los brazos conservan el agarre del arma respecto al torso en el aire. La cámara deja sitio para la mira al separarse de la pared.
- En pausa, abre **Opciones → Delirium → Cámara de GTA IV → Sensibilidad**. Ajusta **General** y luego **Apuntar a pie**. Cada cámara multiplica el valor general. Por ejemplo, 150 % y 80 % dan 120 %. Todo empieza al 100 %. Los ajustes de ratón y mando en primera persona siguen disponibles.
- Se omite la unión de la muñeca si falta la textura o el estado de dibujo es inválido al cargar una partida con rifle.
- Para actualizar desde 0.8 sustituye solo `modloader/SA Delirium/SA-Delirium.asi` con el juego cerrado. Conserva tu INI y los datos locales. No superpongas dos paquetes de complementos.

**Requisitos.** GTA San Andreas clásico **1.0 US** para Windows, en un jugador. Necesitas tu copia de GTA IV para importar los datos. San Andreas de Steam, Definitive Edition y el multijugador quedan fuera.

**Qué cambia en la 0.8.** En primera persona, la cámara sigue a CJ al abrir la puerta, sentarse y pasar al volante. Las manos acompañan el giro y la suspensión. Al saltar de un coche en Tiempo Bala, CJ deja libre la mira. La Gravity Gun atrae objetos en función de su masa y permite lanzarlos juntos.

1. Cierra el juego. Guarda una copia de tus partidas, `DeliriumSA.ini` y `DeliriumPlus-Guardados` si ya los tienes.
2. Extrae **un solo paquete** junto a `gta_sa.exe`. Debe quedar `modloader/SA Delirium/SA-Delirium.asi`. Si vienes de 0.8 R7 con los datos preparados, basta con cambiar ese archivo.
3. Abre el juego. Si faltan los datos, SA se cierra y Windows te pide `GTAIV.exe` o una ISO europea compatible de Xbox 360. Se recomienda la versión de PC para los modelos de armas. Al terminar la importación local, vuelve a abrir SA.

**Para probarlo.** En Opciones → Delirium → Combate, elige Tiempo Bala → Completo. Los saltos en pared funcionan sin la ISO de Total Overdose. Las animaciones PAL son opcionales. Mantén Tab o LB para abrir la rueda de armas.

[Guía y controles](docs/GUIA.es.md) · [Cambios](CHANGELOG.md) · [Notas de la versión](docs/RELEASE-0.8.1.md)

## English

### 0.8.1

- Bullet Time supports aiming and shooting after a head-on wall plant without the Total Overdose ISO. Firing or jumping on keyboard no longer triggers a voluntary fall. B still triggers it.
- Arms carry the weapon grip with the torso during stunts. The wall exit camera leaves room for the reticle.
- In the pause menu, open **Options → Delirium → GTA IV camera → Sensitivity**. Set **General**, then **Aim on foot**. Each view multiplies the general rate. For example, 150% and 80% give 120%. All start at 100%. First-person mouse and controller settings still apply.
- Wrist seams are skipped if the texture is missing or the render state is invalid when loading a rifle save.
- To update from 0.8, close the game and replace only `modloader/SA Delirium/SA-Delirium.asi`. Keep your INI and local data. Avoid stacking two packs of add-ons.

**Requirements.** Classic GTA San Andreas **1.0 US** on Windows, single player. You need your own copy of GTA IV for the local import. The Steam edition of San Andreas, Definitive Edition and multiplayer are unsupported.

**New in 0.8.** In first person, the camera follows CJ as he opens the door, sits down and slides into the driver's seat. His hands follow the wheel and suspension. Diving out of a car in Bullet Time keeps the crosshair clear. The Gravity Gun pulls objects based on their mass and can launch them together.

1. Close the game. Back up your saves, `DeliriumSA.ini` and `DeliriumPlus-Guardados` if present.
2. Extract **one package** next to `gta_sa.exe`. Check for `modloader/SA Delirium/SA-Delirium.asi`. If you're updating from 0.8 R7 with the data already prepared, replace only that file.
3. Launch SA. If data is missing, SA closes and Windows asks for `GTAIV.exe` or a supported European Xbox 360 ISO. The PC edition is recommended for weapon models. Launch SA again after the local import finishes.

**Try it.** Select full Bullet Time in Options → Delirium → Combat. Wall jumps work without Total Overdose. The PAL animations are optional. Hold Tab or LB for the weapon wheel.

[Guide and controls](docs/GUIDE.en.md) · [Changes](CHANGELOG.md) · [Release notes](docs/RELEASE-0.8.1.md)

## Português

### 0.8.1

- O Tempo Bala permite mirar e disparar após o apoio frontal na parede sem a ISO de Total Overdose. Disparar ou saltar com o teclado já não ativa a queda voluntária. B continua a permitir a queda.
- Os braços mantêm a arma junto ao tronco durante as acrobacias. A câmera deixa a mira livre ao sair da parede.
- Na pausa, abre **Opções → Delirium → Câmera de GTA IV → Sensibilidade**. Ajusta **Geral** e depois **Mira a pé**. Cada câmera multiplica o valor geral. Por exemplo, 150% e 80% dão 120%. Todas começam a 100%. Os ajustes de mouse e controle em primeira pessoa continuam disponíveis.
- O desenho da união do pulso é ignorado se a textura estiver ausente ou o estado gráfico for inválido ao carregar uma partida com rifle.
- Para atualizar da 0.8, fecha o jogo e substitui apenas `modloader/SA Delirium/SA-Delirium.asi`. Mantém o INI e os dados locais. Evita sobrepor dois pacotes de complementos.

**Requisitos.** GTA San Andreas clássico **1.0 US** para Windows, no modo de um jogador. Você precisa da sua cópia de GTA IV para a importação local. A edição Steam de San Andreas, a Definitive Edition e o multijogador não são compatíveis.

**Novidades da 0.8.** Em primeira pessoa, a câmera acompanha CJ ao abrir a porta, sentar e passar para o banco do motorista. As mãos acompanham o volante e a suspensão. Ao saltar do carro em câmera lenta, CJ deixa a mira livre. A Gravity Gun atrai objetos de acordo com a massa e permite lançá-los juntos.

1. Feche o jogo. Faça uma cópia dos seus saves, de `DeliriumSA.ini` e de `DeliriumPlus-Guardados` se já existirem.
2. Extraia **apenas um pacote** ao lado de `gta_sa.exe`. Confira se existe `modloader/SA Delirium/SA-Delirium.asi`. Se você usa a 0.8 R7 com os dados preparados, basta substituir esse arquivo.
3. Abra o jogo. Se faltarem dados, o SA fecha e o Windows pede `GTAIV.exe` ou uma ISO europeia compatível de Xbox 360. Use a versão de PC para os modelos de armas. Abra o SA novamente após a importação local.

**Para testar.** Em Opções → Delirium → Combate, selecione o modo completo de Bullet Time. Os saltos na parede funcionam sem a ISO de Total Overdose. As animações PAL são opcionais. Segure Tab ou LB para abrir a roda de armas.

[Guia e controles](docs/GUIA.pt.md) · [Mudanças](CHANGELOG.md) · [Notas da versão](docs/RELEASE-0.8.1.md)

## Créditos · Credits

**AdriiSuizo** · Dirección e integración. **The Grifinn** · Iconos de armas y pruebas. Gracias a PVCPC y colaboradores por Delirium Physics, a SuperSloppers por Large Steal Car 4 y a AlexWalker234 por MGRR-rs. Desarrollo asistido por OpenAI Codex (GPT-6) y Claude. [Créditos completos](CREDITS.md) · [Licencia](LICENSE.md)
