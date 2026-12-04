# Recompensas diárias, missões e conquistas
Implementação inicial C#; interface e testes no Unity ainda pendentes. Valores de jogo provisórios.

## Calendário
Sete dias de coleta: 30, 40, 50, 60, 80, 100, 150 moedas; no sétimo dia, também 2 diamantes. Total por ciclo: 510 moedas e 2 diamantes. Coleta manual, uma por dia UTC, sem anúncio, login ou compra. Não exigir dias consecutivos: ausência não reinicia o ciclo nem tira itens. Depois da sétima coleta reinicia no dia 1, somente no dia seguinte. Dia UTC evita mudança por fuso; interface deve indicar o próximo horário de disponibilidade (00:00 UTC). O relógio regressivo é recusado e o maior dia observado persistido; proteção local limitada, não antifraude contra manipulação do relógio/save.

## Missões diárias
- Hora da comida: alimentar 2 vezes, 20 moedas.
- Bem hidratado: beber 2 vezes, 15 moedas.
- Panda limpinho: higiene 1 vez, 20 moedas.
- Hora de brincar: brincar 2 vezes, 20 moedas.
- Muito carinho: carinho 3 vezes, 15 moedas.
Contam ações bem-sucedidas do serviço de economia e GameSession.Pet. Não concedem progresso por compras ou ações recusadas. Missões renovadas à meia-noite UTC; contador e marca de coleta reiniciam. Prêmios não coletados não acumulam. Não alterar necessidades para forçar missões.

## Conquistas permanentes
Primeira refeição (1, 25 moedas); Gotas de cuidado (25 bebidas, 75 moedas +1 diamante); Brilho impecável (25 higienes, 75 +1); Melhores amigos (50 brincadeiras, 100 +2); Um mundo de carinho (100 carinhos, 100 +2); Pequeno explorador (nível 5, 100 +1); Grande companheiro (nível 10, 200 +2). Cada prêmio somente uma vez. Nível é derivado do XP já existente. Histórico de ações começa nesta versão; não inventar ações antigas. Carteira cheia: recusar coleta sem marcar prêmio como recebido.

## Integração
RewardState e RewardService, compartilhado por EconomyService e GameSession. Save v4 migra v1/v2/v3; mantém necessidades, XP, carteira, inventário, roupas e configurações. Contadores, maior dia observado e máscaras de coleta são persistentes. Usar IDs estáveis; nunca mudar a ordem dos arrays de missões/conquistas sem migração das máscaras. A futura UI consulta DailyMissions/LifetimeAchievements, ProgressOf e IsClaimed; ClaimGift, ClaimMission e ClaimAchievement são as únicas coletas públicas. Ao sucesso, chamar TrySave e informar falhas, sem conceder prêmio novamente. Saldo e marca são gravados no mesmo snapshot; backup antigo pode restaurar estado anterior, e não há garantia de transação durável imediata ou antifraude online. SuperDB não alterado.

Lobby: exibir pop-up apenas se IsGiftAvailable, depois de carregar e sem interromper tutorial/outro modal. Calendário com sete caixas, coletar, fechar; não abrir repetidamente na mesma sessão se dispensado. Missões e conquistas em painel separado, barra de progresso, estado coletável/coletado e feedback de prêmio. Não exibir contagem falsa.

## Testes
RewardSmoke testa ciclo, ausência, duplicação, ações inválidas, missões, conquistas, relógio, carteira cheia e migração. SaveSmoke verifica round-trip do prêmio. CI anterior de progressão aprovado (run 47249431475); nova execução precisa confirmação. Unity/Android, UX e relógio real pendentes.
