# Navegação e abertura — implementação inicial
03/12/2026. Código inicial enviado à main; não há cena Unity montada nem APK validado.

## Navegação
NavigationService define os cinco ambientes com IDs estáveis, nomes PT-BR e caminhos de arte verificados no Git: living_room/sala_de_estar.jpg, kitchen/cozinha.jpg, bathroom/banheiro.jpg, bedroom/quarto.jpg, wardrobe/guarda_roupa.jpg. Ícones existentes de casa, cozinha, banheiro, quarto e roupas. Setas avançam/retrocedem em ciclo, menu seleciona ID, destino inválido ou atual não altera estado. O estado do Panda e a roupa são compartilhados. O save guarda o último ambiente; uma nova abertura completa leva à sala, conforme o fluxo aprovado. Retorno de suspensão não reinicia a abertura.

## Abertura
OpeningFlow controla Splash → Loading → Welcome (primeiro acesso) ou Lobby. Loading restaura sessão e prepara as referências dos cinco ambientes; progresso por etapas concluídas (0, 50 e 100%), não por tempo fictício. Falha apresenta mensagem e nova tentativa sem apagar o progresso. Visitante não exige rede, autenticação, microfone nem Start. Boas-vindas persistidas, não equivalem a consentimento legal. Splash controlada de 1,25s provisórios, além da eventual tela nativa.

## Modais
Apenas um modal ativo; Configurações pode abrir Minha conta, Ajuda ou Privacidade, com retorno ao pai ao fechar. Inventário, loja, missões e conquistas têm rotas, não interfaces funcionais completas. Recompensa diária abre somente se disponível, após 1s no lobby e sem tutorial/modal concorrente; dispensa impede novo pop-up automático na mesma sessão. Coletar usa RewardService e tenta salvar; não concede valores da interface. Tutorial real ainda precisa ser integrado e informar SetTutorialActive. Login SuperDB ainda não implementado.

## Integração futura no Unity
- Criar cena inicial com Canvas adaptável landscape 16:9, EventSystem, painel Splash, Loading, Welcome, Lobby e Error; controlador ativo fora dos painéis.
- Adicionar UnitySaveController em objeto raiz persistente; UnityOpeningController inicia a sessão no loading, e não no Awake. Atribuir os cinco painéis, textos, Slider, saves e rooms.
- UnityRoomController recebe Image de cenário, CanvasGroup para fade apenas do fundo, título e cinco RoomSpriteBinding com sprites importados. Manter Panda e HUD em camadas independentes. Controlador ativo durante preparação; fundo pode ficar oculto até lobby. Atribuir botões às ações SelectRoom(id), NextRoom, PreviousRoom. Fade 0,15s por fase provisório. Sem leitura de caminhos Assets no APK.
- UnityLobbyModalController controla painéis de modais distintos, grupo de controles do lobby (sem incluir os modais), texto de prêmio, botão de coleta e feedback. Conectar OpenSettings/OpenAccount etc. apenas a painéis funcionais; Close e CollectGift. Não ativar opções vazias. Ligar tutorial real e botão de voltar. Deslize, áreas seguras, importador automatizado, animação Panda e HUD final ainda pendentes.
- Não existe ProjectSettings/Packages/cenas completos nesta etapa; configuração e teste no Editor obrigatórios. Nenhuma alteração no SuperDB.

## Testes
NavigationSmoke verifica ordem, ciclo, IDs, estado compartilhado, splash, falha/retry, boas-vindas, retorno, modais, tutorial, recompensa não repetida e persistência. Testes de recompensas anteriores passaram (47250053119). Nova execução CI a confirmar; scripts Unity não são compilados pelo smoke .NET.
