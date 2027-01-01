# DeliriumPlus SA 0.8.2 · PC

## 0.8.2 PC · RF

- **Portal Gun.** Coloque um portal na rua e outro na parte de baixo da ponte de Grove Street para ganhar velocidade em queda contínua. Você também pode atravessar a pé ou de carro. Para veículos, use portais grandes e alinhe a borda inferior com o chão.
- **Gravity Gun.** Segure um objeto ou um pedestre e empurre-o pelo portal. O contorno continua visível do outro lado.
- **Veículos e quedas.** CJ pode quebrar o vidro de um carro trancado, fazer uma ligação direta e arrancar. Se alguém puxar CJ para fora, o corpo reage à queda e você recupera o controle quando ele se levanta. Quedas altas e rolamentos curtos têm transições próprias.
- **Combate.** Esta versão revê a empunhadura das armas, a cobertura em veículos, a passagem por cercas, as granadas, a câmera da M4 e a mira telescópica. O clarão acompanha a boca do cano durante os saltos em câmera lenta e segue a mão que dispara ao usar duas armas.

**Para atualizar da 0.8, 0.8.1 ou de uma revisão anterior da 0.8.2** com os dados de GTA IV já importados, feche o jogo. Use o ZIP **Solo-ModLoader** para substituir `modloader/SA Delirium/SA-Delirium.asi` e copie `Umbral.pcm` ao lado de `gta_sa.exe` para ouvir os portais. Mantenha o INI, os saves e os dados locais.

**Para testar a Portal Gun**, ative **Opções → Delirium → Armas → Pistola de gravidade** e reinicie o jogo. A pé e fora de uma missão, pressione **P**. Mire com o botão direito, dispare com o esquerdo e troque de cor com **R**. **N** muda o tamanho e **U** fecha os dois portais.

**No controle Xbox**, abra o trainer com **direcional para baixo + X** e selecione a Portal Gun. Mire com **LT**, dispare com **RT** e toque em **LB** para trocar de cor. **LT + direcional para cima** muda o tamanho. Solte os dois gatilhos e toque no direcional para baixo para fechar os dois portais.

**Outros controles**

- **J** abre o portal roxo e **L** o azul. No controle, segure **LT** e pressione esquerda ou direita no direcional. Os dois portais precisam de espaço para aumentar de tamanho.
- **K** equipa a Gravity Gun. Segure o botão esquerdo para pegar um objeto e use a roda do mouse para ajustar a distância. Para lançar, segure também o botão direito e solte-o.
- Com uma arma de fogo compatível, **Shift** sem mirar dá um salto normal. Ao mirar, pressione **Espaço** para rolar na direção de **WASD** ou **Shift** para o salto especial com o Tempo Bala ativo em **Opções → Delirium → Combate**.

**Limitações conhecidas.** Em algumas travessias de carro pode aparecer uma faixa escura junto ao aro roxo. A parte de baixo das caixas pode ficar escura demais e parte da Portal Gun pode atravessar o chão quando CJ cai. Houve pausas isoladas durante os testes e a causa ainda está em investigação.

## 0.8.1 PC

- O Tempo Bala permite mirar e disparar após o apoio frontal na parede sem a ISO de Total Overdose. Disparar ou saltar com o teclado já não ativa a queda voluntária. B continua a permitir a queda.
- Os braços mantêm a arma junto ao tronco durante as acrobacias. A câmera deixa a mira livre ao sair da parede.
- Na pausa, abre **Opções → Delirium → Câmera de GTA IV → Sensibilidade**. Ajusta **Geral** e depois **Mira a pé**. Cada câmera multiplica o valor geral. Por exemplo, 150% e 80% dão 120%. Todas começam a 100%. Os ajustes de mouse e controle em primeira pessoa continuam disponíveis.
- O desenho da união do pulso é ignorado se a textura estiver ausente ou o estado gráfico for inválido ao carregar uma partida com rifle.
- Para atualizar da 0.8, fecha o jogo e substitui apenas `modloader/SA Delirium/SA-Delirium.asi`. Mantém o INI e os dados locais. Evita sobrepor dois pacotes de complementos.

## 0.8 PC · R8 · Câmera em primeira pessoa e volante

- Ao abrir a porta, sentar, passar do banco do passageiro para o volante e sair, a câmera acompanha a cabeça de CJ. Você pode olhar ao redor durante a entrada.
- As mãos e o volante acompanham a mesma posição visual da carroceria e da suspensão.

Para atualizar da R7 no PC, feche o jogo e substitua apenas `modloader/SA Delirium/SA-Delirium.asi`. Mantenha suas configurações, partidas salvas e dados locais do GTA IV.

## 0.8 PC · Revisão da R7 · Feridas de bala

- A pintura segue o corte da carroçaria. Os ocupantes mantêm o movimento do carro e procuram espaço para se levantar. O trânsito trava perante os destroços.
- A saída em andamento adapta a animação de IV à largura da porta antes de passar à física.
- Ao saltar do carro em câmera lenta, a câmera deixa a mira livre durante o salto e acompanha CJ no rolamento, mesmo sem as animações opcionais. Na saída normal, CJ se levanta uma única vez após rolar no chão.
- Na primeira pessoa a pé, o corpo acompanha a câmara depois de 75°. CJ mantém a cabeça nos reflexos.
- O trainer guarda a Gravity Gun antes de entregar um conjunto de armas. As marcas de bala acompanham a pele durante a corrida e só aparecem em CJ quando o impacto lhe tira vida. Os tiros absorvidos pelo colete já não deixam marcas momentâneas.
- Se houver memória livre suficiente, o limite original de 50 MiB passa para 128 MiB. Usa `StreamingMB=0` em `[DeliriumSA]` para manter o valor do jogo. Os limites já alterados são respeitados.

## 0.8 — PC · 24 de dezembro de 2026
- A atração vermelha da Gravity Gun é progressiva, com força e velocidade por categoria e massa.
- Objetos móveis/quebráveis e fragmentos de katana elegíveis entram no campo; elementos fixos, pickups, objetos de missão e cenas permanecem protegidos.
- Até três camadas ligadas por contato, suporte elipsoidal, compensação da gravidade nativa (20 m/s²) e ragdolls (9,81 m/s²), pressão magnética suave e deslocamento tangencial quando bloqueado abaixo do núcleo, sem posições fixas. O lançamento inclui as camadas exteriores ligadas.
- As demais funções de PC FinalV5 são mantidas. Android não faz parte desta atualização.


## Ajustes herdados da versão 0.7.5

Uma instalação nova começa com **GTA SA Plus**, direção clássica, física melhorada e efeitos gráficos pesados desligados. **GTA IV** ativa movimento, combate, direção e armas de IV. **Delirium** ativa os extras. Ajuste cada opção como preferir e reinicie quando o menu pedir.

Em **Sangue e cortes**, ative **Katana MGR** e escolha **Trama**, **Energia** ou **Alvo**. A guarda com as duas mãos acompanha a opção Katana MGR. A guia fica atrás do corpo de CJ e a Trama ganha contraste ao olhar para baixo. A mira da motosserra tem uma opção própria. Mova o mouse para olhar para cima ou para baixo. Use Q/E ou o direcional para girar o plano. Segure o ataque e mova o mouse na horizontal ou use o analógico direito. Solte o ataque para cortar. A caixa indica um alvo próximo. O resultado depende do alcance e da interseção da lâmina.

**Desempenho** é independente. Automático seleciona o menor nível indicado pela RAM, CPU e GPU durante o carregamento. Baixo reduz a distância de simulação e o número de corpos, fragmentos e gotas. As opções individuais são preservadas.


Extrai o conteúdo junto a `gta_sa.exe`. Não há instalador. Se faltarem dados do GTA IV, o SA fecha ao iniciar e o Windows abre a janela de seleção de ficheiros. Seleciona `GTAIV.exe` ou uma ISO para Xbox 360 compatível da tua cópia legal. Abre o SA novamente após a importação. Se cancelares, o jogo fica fechado. Ao atualizar, mantém `DeliriumSA.ini`, as partidas e `DeliriumPlus-Guardados`. Os dados substituídos ficam em `Delirium-anterior`.

Usa o San Andreas clássico 1.0 US no Windows. Guarda uma cópia das partidas, de DeliriumPlus-Guardados e de DeliriumSA.ini antes de atualizar. Fecha o jogo e extrai o RAR com extras junto ao gta_sa.exe. Se já tiveres ASI Loader e Mod Loader, podes escolher apenas o ZIP. Mantém as opções e partidas ao atualizar.

No primeiro arranque público escolhe o GTAIV.exe da tua instalação legal de PC ou a ISO europeia compatível da tua cópia de Xbox 360. Para os modelos de armas recomenda-se a versão de PC. Se cancelares ou a origem for inválida, o jogo fecha. Volta a abrir quando terminar. Em Pausa → Opções → Delirium → Combate, seleciona Tempo de bala → Completo. Aproxima-te de uma parede livre, de frente ou de lado, e salta na sua direção. Só salto mantém a câmara lenta sem saltos na parede. Não precisas do Total Overdose. Se já tens as animações da tua cópia PAL, o jogo usa-as automaticamente. Só para importar estas animações opcionais, fecha o SA e executa `Preparar extras.cmd` com a tua ISO PAL da PS2 (SLES_534.92), Python 3.12 x64 e os pacotes em `DeliriumPlus/requirements.txt`.

Abre o trainer com F7 ou direcional para baixo + X. Usa as setas e confirma com Enter ou A. Retrocesso ou B volta atrás. Em Armas escolhe os pacotes 4, 5 ou 6 para faca, katana ou motosserra. Mantém Tab ou LB, aponta com o rato ou o analógico direito e muda com a roda ou o direcional para os lados. Solta para equipar. V ou Back alterna a câmara. Com a katana ou a motosserra, aponta a um peão compatível até quatro metros, mantém o ataque, orienta o plano e solta. Para o tempo de bala, salta com uma pistola e mantém a mira. Move o rato ou o analógico direito como em terra. A câmara oscila ligeiramente sem desviar a mira. Configura em Pausa → Opções → Delirium.

### Modo livre

- **Punhos e última arma.** A pé, deixa de apontar e toca em Tab ou LB para ficares de mãos vazias. Toca novamente para voltares à arma anterior, incluindo a soqueira. Mantém premido para abrir a roda.
- **Ícones.** Nos ajustes de Delirium → Armas → Ícones de armas, escolhe Original, Sem cor ou Com cor. Os dois conjuntos de The Grifinn aplicam-se ao HUD e à roda. Podes alterar a disposição do HUD em separado.
- **Postura e efeitos.** Em CJ podes ajustar a forma de segurar a AK, as submetralhadoras e o RPG. Em Geral podes alterar o som e a transição da roda, bem como a luz e a sombra da arma. Para a arma projetar sombra, ativa as sombras móveis.

- **Trainer**. Em Definições de Delirium → Geral podes ativar ou desativar o menu. Ao desativá-lo, F7 e o atalho do comando deixam de abrir o menu. Podes voltar a ativá-lo na pausa.
- **Garagem**. A pé, abre o F7 e entra na categoria dos veículos. Usa as setas laterais para mudar de categoria e as setas para cima e para baixo para ver o modelo. Confirma com Enter. A cor pode variar.
- **Corte**. Com a katana ou a motosserra, mantém o botão direito do rato. Move o rato para olhar à volta. Q e E rodam o plano. Mantém o botão central para mudar o ponto de corte. Mantém o botão esquerdo para ajustar o ângulo e solta-o para cortar. Solta o direito para voltar à velocidade normal.
- **Gravity Gun**. Ativa-a no F7. Aponta com o botão direito, usa Q para alternar entre raio e onda e mantém o esquerdo no modo de raio para agarrar. Com um alvo agarrado, toca em U ou RB para ligar ou desligar a atração. Ao soltar, o raio volta ao normal. No ar, prime B para ativar a queda física. Com a arma baixa, toca em Tab para a guardar ou sacar.
- **Saída acrobática**. Conduz um automóvel normal (incluindo desportivos, berlinas e carrinhas) entre 57 e 127 km/h. Numa mota, segue em frente a partir de 48 km/h sem passageiro. Procura uma reta livre fora de missões, com espaço à esquerda, sem apontar nem disparar. Testado com um Sultan a 70 km/h. Estes limites aplicam-se apenas à acrobacia. Mantém Q para te inclinares e prime E para saltar. Para cancelar, solta Q antes de premires E.
