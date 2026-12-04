# Configuração Unity e gerador da cena inicial
04/12/2026. Estrutura inicial e código gerador adicionados; Unity Editor não executado. Boot.unity e APK ainda não gerados.

## Base
Unity 6.3 LTS, referência inicial 6000.3.0f1 (https://unity.com/releases/editor/whats-new/6000.3.0f1); não necessariamente patch mais recente. Unity UI (uGUI), Canvas 2D, sem URP ou pacote pago. Android como alvo; identificador provisório br.com.pandinhax.game. Assets preservados. ProjectSettings restantes, .meta e packages-lock.json devem ser gerados pelo Editor e versionados.

## Primeira execução
1. Instalar Unity Hub, Unity da versão ProjectVersion.txt e módulos Android Build Support, SDK/NDK e OpenJDK.
2. Atualizar/clonar Git e adicionar a raiz jogo-1.0 ao Hub como projeto existente. Aguardar importação. Se Hub não aceitar a estrutura mínima, abrir executável Unity com -projectPath, sem criar projeto por cima dos Assets.
3. Confirmar Console sem erros. EventSystem usa StandaloneInputModule; se Input System novo for exclusivo, selecionar Input Manager clássico ou Both e reiniciar.
4. Menu Pandinha X > Montar cena inicial. O script importa sprites obrigatórios, monta GameObjects, referências, UnityEvents, Canvas e Build Settings e salva Assets/PandinhaX/Scenes/Boot.unity. Não sobrescreve Boot existente.
5. Play para validar splash, loading, boas-vindas, lobby, prêmio, navegação, HUD, carinho, sono e save. Build Profiles > Android > Switch Platform para preparar build.
6. Versionar .meta, ProjectSettings, packages-lock.json, Boot.unity. Nunca Library, Temp, Logs, UserSettings ou builds.

## Gerador
Logo real, splash/loading, boas-vindas, erro/retry, cinco cenários e ícones reais, Panda neutro/piscada, doze trajes principais, HUD de moedas/diamantes/nível/XP e seis necessidades, setas/menu, carinho por toque, dormir/acordar, pop-up simples de recompensa, área segura e escala 1920x1080. Fundo preserva proporção. Fonte interna e botões planos provisórios. Referências Sprite atribuídas no Editor, não carregadas por caminho Assets no runtime.

## Limitações
Gerador e scripts Unity ainda não compilados nem executados; CI .NET testa núcleo, não Editor. Arte e layout não validados em execução. Próximo: loja/inventário, ações de cuidado por cômodo, guarda-roupa interativo, missões, configurações e calendário completo; depois áudio, animações, VFX, tutorial, SuperDB e APK. Nenhuma alteração no SuperDB.

Atualização: gerador também monta loja e inventário com seis cartões por página, filtros, 59 sprites e ações por ambiente. Ver [interfaces](LOJA-INVENTARIO-E-CUIDADOS.md). O gerador continua sem sobrescrever Boot existente.

Atualização: gerador monta também nove modais, incluindo ajustes persistentes, informações de conta visitante/ajuda/privacidade, missões, conquistas e calendário. Ver [configurações e recompensas](CONFIGURACOES-E-RECOMPENSAS-VISUAIS.md). Áudio e permissões ainda não integrados.

Atualização: volumes de música/efeitos e vibração ligados ao serviço UnityGameAudio. Sons sintetizados provisórios, validação em aparelho pendente; qualidade gráfica permanece preferência. Ver [áudio](AUDIO-E-VIBRACAO.md).

Atualização: gerador liga UnityPandaAnimator e UnityPandaVfx; dez sprites de efeito, expressões e reações. Ver [animações](ANIMACOES-E-EFEITOS.md). Ainda exige execução no Editor.

Atualização: gerador inclui banner de tutorial e modal Puzzle, com sprites existentes, toque e campanha local persistida. Ver [tutorial e puzzle](TUTORIAL-E-PUZZLE.md).
