# DeliriumPlus SA 0.7.3 · PC · Guia completo

[Página inicial](../README.md) · [Español](GUIA.es.md) · [English](GUIDE.en.md) · **Português**

**GTA San Andreas clássico 1.0 US no Windows.** Se você parte do jogo limpo, escolha o **RAR com extras**. É necessária uma cópia compatível de GTA IV para a primeira importação. Os gráficos avançados e as acrobacias são preparados à parte.

| O que você já tem | Baixe apenas uma opção |
|---|---|
| O jogo limpo | `DeliriumPlus-SA-0.7.3-ModLoader-extras.rar` |
| ASI Loader e Mod Loader instalados e funcionando | `DeliriumPlus-SA-0.7.3-Solo-ModLoader.zip` |

A 0.7.3 é instalada por extração. Abra sempre o `gta_sa.exe` do seu jogo. Esta edição é para um jogador. A Definitive Edition e os clientes multijogador não têm suporte.

As ferramentas auxiliares mantêm os nomes e as mensagens em espanhol: **Comprobar audio.cmd** é a verificação de áudio e **Preparar extras.cmd** é o assistente dos extras. O menu dentro do jogo aparece em inglês, a não ser que o seu jogo esteja em espanhol.

## Primeira instalação

1. Feche o GTA. Faça uma cópia dos seus saves e da pasta do jogo. Confirme que você pode gravar nessa pasta.
2. Extraia **todo o conteúdo** do download ao lado de `gta_sa.exe`. Deve ficar `modloader\SA Delirium\SA-Delirium.asi` dentro da pasta do jogo. Evite `modloader\modloader` e a subpasta com o nome do RAR.
3. Com o GTA fechado, execute **Comprobar audio.cmd** uma vez. Se ele detectar um problema, siga as Dúvidas frequentes antes de jogar.
4. Abra `gta_sa.exe`. Quando ele pedir a fonte, selecione o **GTAIV.exe** da sua instalação completa de GTA IV para PC ou uma **ISO compatível de GTA IV para Xbox 360**. Espere o aviso de importação e feche o jogo.
5. Para jogar com a base, abra `gta_sa.exe` de novo. Para adicionar gráficos avançados ou o Bullet Time, siga a seção seguinte antes de abrir de novo. Procure **Options → Delirium + Plus by AdriiSuizo**.

O RAR inclui Ultimate ASI Loader, Mod Loader, GInput, CLEO e CLEO+, SilentPatch, Framerate Vigilante, Widescreen Fix e modo janela. O ZIP usa os carregadores que você já tem. Os dois incluem o trainer do Delirium e respeitam um GInput externo. Evite duplicar esses componentes. Proper Fixes e UltimateFP são externos.

## Gráficos avançados e Bullet Time

Este passo é opcional. É feito uma vez, com o San Andreas fechado. Os dados são gerados no seu PC a partir dos seus jogos.

| Opção do assistente | O que você precisa selecionar |
|---|---|
| 1 · Gráficos avançados | O `GTAIV.exe` compatível de PC. São preparadas as 18 tabelas de iluminação, nuvens, água e materiais. Esta opção exige a edição de PC mesmo que você tenha usado uma ISO para a base. |
| 2 · Bullet Time | A sua ISO europeia de **Total Overdose para PS2**, edição `SLES_534.92`. São preparados 172 clipes e o modo completo é ativado. |
| 3 · Os dois | Os dois arquivos acima, nessa ordem. |

1. Para estes extras use o **Python 3.12 de 64 bits** com o lançador `py`. Abra um terminal na pasta que contém `gta_sa.exe` e instale os componentes do assistente com este comando.

   ```powershell
   py -3.12 -m pip install -r "DeliriumPlus\requirements.txt"
   ```

2. Dê dois cliques em **Preparar extras.cmd**, escolha 1, 2 ou 3 e selecione os seus arquivos. Espere terminar. Só o assistente precisa do Python.
3. Abra o jogo. Em **Graphics settings** você pode escolher o perfil Light. Para as acrobacias use **Delirium settings → Bullet time: full** em terceira pessoa.

## Atualizar a partir de outra versão

1. Feche o jogo. Guarde fora da pasta do GTA o mod antigo, `DeliriumSA.ini` e `DeliriumSA-local-v3`. Assim você pode voltar atrás e a 0.7.3 vai gerar os seus ajustes e dados novos. Mantenha os saves.
2. Se você tinha a edição direta, retire também o `DeliriumSA.asi`, o `sa_delirium_bootstrap.dll`, a variante `_avx2` e o `IVDriverPose.asi`, se existirem. Verifique a raiz, `scripts` e `plugins`. Não mexa nos arquivos de outros mods.
3. Se os dois carregadores funcionam, use o ZIP. Extraia tudo, incluindo `DeliriumPlus` e `Preparar extras.cmd`. Execute `Comprobar audio.cmd` e repita a importação e os extras que quiser. Refaça as suas preferências pelo menu. Copiar um INI antigo inteiro pode desativar opções novas.
4. Para voltar atrás, restaure juntos o mod, os ajustes e o cache da cópia anterior.

## Dúvidas frequentes

**Preciso mudar o perfil para usar a otimização?** Ela é aplicada automaticamente quando os efeitos correspondentes estão em uso. Você pode manter os seus ajustes atuais.

**O jogo fecha ao iniciar ou carregar um save?** Com o GTA fechado, abra `Comprobar audio.cmd` ao lado de `gta_sa.exe`. Se ele indicar **OK**, deixe o áudio como está. Essa verificação detecta uma falha específica do antigo carregador `vorbisFile.dll` quando falta o `vorbisHooked.dll`.

Se ele detectar essa falha, selecione o `vorbisFile.dll` original da sua própria cópia limpa de **San Andreas** ou o `vorbisHooked.dll` original do seu backup. Confira o caminho e digite **SI** para confirmar. A ferramenta compara a impressão SHA-256 antes de copiar. Se você não tiver o arquivo, cancele e recupere os originais a partir da sua mídia de instalação. Evite baixar DLLs soltas.

- Com o `winmm.dll` do RAR, a ferramenta restaura o `vorbisFile.dll` e guarda o carregador anterior como `vorbisFile.dll.antes-Delirium072.bak`.
- Se você usa o carregador antigo sem esse `winmm.dll`, mantenha o carregador e reponha apenas o arquivo que falta.
- Diante de uma versão desconhecida, a ferramenta para sem alterá-la. Para desfazer um reparo, feche o jogo e restaure o seu backup. Extrair os arquivos, por si só, não repara uma instalação danificada.

**Onde está o instalador EXE?** Só há RAR e ZIP. O ASI traz as ferramentas internas que preparam os dados locais na primeira vez. Você pode vê-las em uma pasta `.Delirium-ModLoader-…`. Não é preciso executá-las à mão.

**Basta copiar o GTAIV.exe?** É necessária a instalação de GTA IV com os seus arquivos. O seletor usa o executável para localizá-la. A importação desta versão foi verificada com o GTA IV da Steam. A opção de Xbox 360 foi mantida sem um novo teste dessa edição.

**Preciso do Total Overdose para jogar?** Só se você quiser as acrobacias dele. Você pode preparar os gráficos sem instalar o Bullet Time. Para adicioná-lo depois, feche o GTA e use a opção 2.

**O que faço se faltar uma tabela ou um banco?** Com o GTA fechado, repita o assistente. Se ele indicar arquivos diferentes ou um cache danificado, guarde à parte `DeliriumSA-local-v3` e `DeliriumSA.ini` e repita a instalação a partir do passo 3. Não misture dados de duas versões.

**Por que o menu não aparece ou o jogo trava ao carregar?** Verifique primeiro se o jogo limpo abre, se você usa a edição clássica 1.0 US compatível e se o caminho do passo 2 está certo. Feche outras instâncias. Teste sem outros mods e confirme que há apenas uma cópia de cada carregador. Se continuar falhando, diga se acontece ao abrir, ao iniciar um jogo novo ou ao carregar. Anexe `SA-Delirium-ModLoader.log` e `modloader\modloader.log`, se existirem, ocultando os seus caminhos pessoais.

**O controle não responde?** O GInput precisa do XInput 1.3 do DirectX de 32 bits. Confirme que há apenas um gerenciador de controle. Se você já tinha o GInput, a sua configuração pode ser diferente dos controles padrão.

**Como eu removo?** Restaure a sua cópia limpa. As pastas compartilhadas podem conter arquivos de outros mods ou do jogo. Guarde os seus saves à parte.

Consulte `Documentacion` no download para os créditos e as licenças. O histórico de créditos também reúne colaborações de edições anteriores.

## O que muda

- **O Bullet Time** adiciona saltos em várias direções, rebote frontal na parede, corrida lateral pela parede e saída acrobática do carro. Você também pode rebater em um carro parado. No rebote frontal você pode se impulsionar andando e manter a câmera lenta até aterrissar.
- **Os gráficos** trazem sombras em movimento, luz solar, névoa suave e nuvens volumétricas. O asfalto, a água e a lataria mudam com o clima.
- **O trainer** permite ajustar a hora minuto a minuto ou acelerar o ciclo do dia com o menu fechado.

## Bullet Time

Entre em **Options → Delirium + Plus by AdriiSuizo → Delirium settings**. Escolha **Bullet time: full** para as acrobacias, **dive only** para o salto livre ou **off** para desativar. Você pode desativar o efeito visual separadamente. Em **Graphics settings** você pode escolher o perfil **Light** se precisar de mais fluidez.

Teste no modo livre e em terceira pessoa, com espaço para aterrissar. As acrobacias completas exigem o banco de animações do Total Overdose PAL (PS2, SLES_534.92). Se você usa o UltimateFP, volte para a terceira pessoa.

| Manobra | Como fazer |
|---|---|
| Salto livre | Com uma pistola equipada, escolha a direção e aperte o pulo. Segure a mira para prolongar a câmera lenta. |
| Rebote frontal | Fique de frente para uma parede, avance reto e aperte o pulo uma vez. Evite a diagonal. |
| Corrida pela parede | Fique paralelo ao muro. Marque com clareza o lado do muro e aperte o pulo uma vez. |
| Saída acrobática | Ao volante e em movimento, segure **X** no teclado ou **↑ do direcional** no controle. Quando CJ se inclinar para fora, sem soltar o botão, aperte a tecla de sair do veículo, normalmente **F** ou **Y**. |

Se você apertar só **F** ou **Y**, CJ sai do veículo da forma habitual. Se CJ não se inclinar para fora, verifique a velocidade, o espaço ao lado da porta e se outra função usa esse botão. Solte o botão de preparação antes de confirmar para cancelar.

## Controles padrão

| Ação | Teclado e mouse | Controle Xbox |
|---|---|---|
| Entrar ou sair da cobertura | B | RB |
| Trocar de ombro ao mirar | 1 | Direcional ← ou → |
| Mudar o zoom ao mirar em terceira pessoa | Roda | Apertar o analógico direito |
| Aproximar ou afastar a câmera enquanto mira | V | Select / Back |
| Abrir o trainer durante o jogo | F7 | Direcional ↓ + X |
| Escolher linha ou mudar opção | ↑ ↓ ou ← → | Direcional |
| Aplicar | Enter | A |
| Fechar | Backspace ou F7 | B |

### Hora e timelapse

1. Abra o trainer e aperte **↑** uma vez para chegar em **Hora**.
2. Use **+ / −** ou **→ / ←** para ajustar um minuto. Segure para repetir.
3. Aperte **Enter** ou **A** para iniciar o timelapse. Você pode fechar o menu. Avançam **20 minutos de jogo por segundo** e as nuvens acompanham o relógio.
4. Volte em **Hora** e aperte **Enter** ou **A** para retomar o ritmo normal. Use o ajuste de hora fora das missões.

## Créditos

Direção e integração de **AdriiSuizo**. Testes de **Grifinn**. Desenvolvimento assistido por OpenAI Codex (GPT-6) e Claude. Obrigado a PVCPC e colaboradores pelo Delirium Physics e a SuperSloppers pelo Large Steal Car 4. Os projetos e componentes externos mantêm os seus próprios créditos e licenças.
