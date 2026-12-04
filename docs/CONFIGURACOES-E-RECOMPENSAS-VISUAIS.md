# Configurações, missões, conquistas e calendário — interface inicial
04/12/2026. Código e gerador enviados à main; ainda não executados no Unity.

## Configurações
Ajustes no topo direito: sliders de música e efeitos (0–100%), preferência de vibração, qualidade gráfica (baixa/média/alta), botão Salvar e salvamento ao fechar. Valores restaurados do GameSettings, sem migração adicional. Áudio, vibração e qualidade efetiva ainda não estão ligados a serviços de execução; a tela sinaliza que são preferências locais. Idioma PT-BR fixo. Notificações e microfone não são solicitados nem apresentados como funções ativas. Minha conta informa estado visitante e futura vinculação SuperDB; nenhum botão de login fictício. Como jogar apresenta instruções e não substitui tutorial interativo. Privacidade informa a condição de desenvolvimento, não é a política jurídica definitiva. Voltar dos subpainéis retorna aos ajustes.

## Missões e conquistas
UnityRewardPanel mostra 5 missões e 7 conquistas, nome, progresso real, meta, prêmio e botão de coleta. Atualiza a cada 0,5s enquanto aberto; coleta somente no modal correto, via RewardService, bloqueia duplicação, tenta salvar e exibe erros no painel. Valores são do núcleo. Missões renovam por dia UTC. Testar troca de data, carteira cheia, save após coletar e retorno à tela.

## Calendário
UnityGiftCalendar mostra sete dias e valores consultados do RewardService, estados coletado/disponível/aguardando, indicação da próxima coleta em horário local e bloqueio do botão quando indisponível. Ao terminar o ciclo, exibe sete dias coletados até a próxima virada UTC. Pode abrir pelo botão Presente mesmo após dispensar o pop-up; abertura manual também evita repetição automática na sessão. Sem anúncios ou login. A coleta mantém o fluxo anterior (fecha modal após sucesso, feedback no lobby); erros aparecem dentro do modal. Proteções locais não equivalem a antifraude online.

## Integração
PandinhaExtraPanels.cs estende o gerador e PandinhaSceneBuilder conecta os nove modais e eventos. Nova Boot.unity gerada pelo menu Pandinha X > Montar cena inicial incluirá estas telas. O gerador não sobrescreve cena existente; preserve qualquer cena já criada. Testes C# verificam a lógica de calendário, fim de ciclo e abertura manual; CI .NET não compila Unity. Validar layout, sliders/toggle, persistência, navegação entre subpainéis, prêmios e toque em Play Mode e Android. Não houve alteração no SuperDB.

## Próxima etapa
Áudio, efeitos sonoros e vibração, aplicação das preferências e depois animações/VFX e tutorial. Integração online e APK pendentes.

Atualização: volumes de música/efeitos e vibração ligados ao serviço UnityGameAudio. Sons sintetizados provisórios, validação em aparelho pendente; qualidade gráfica permanece preferência. Ver [áudio](AUDIO-E-VIBRACAO.md).
