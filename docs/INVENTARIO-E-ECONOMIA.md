# Inventário e economia — implementação inicial
Código C# independente do Unity. InventoryState, WalletState, ItemCatalog, EconomyService; acesso por GameSession.Economy.

## Regras
Novo perfil: 200 moedas, 10 diamantes, 3 maçãs, 3 águas, 2 sabonetes e 1 bola. Valores provisórios de balanceamento. Save v2 migra v1 uma vez, preservando estado do pet/configurações. Limite de saldo 1 bilhão por moeda, 999 por pilha e 500 IDs distintos; rejeita negativos e pilhas inválidas. Compras calculadas pelo catálogo, sem preço fornecido pela UI. Brinquedos e trajes são únicos; consumíveis descontados apenas após ação válida com benefício. Não alimentar durante sono, nem consumir se a necessidade já estiver cheia (exceto quando outro benefício for aplicável). Brinquedos reutilizáveis, intervalo de 10 segundos por sessão. Sem compras reais. Grant interno reservado aos futuros sistemas de recompensas. Compra de roupa não equipa; equipar será implementado depois. Regras por ambiente e gestos ainda serão ligadas à interface.

## Catálogo inicial lógico (10)
Maçã 10 moedas (+15 saciedade), bambu 5 (+10), banana 12 (+20), água 5 (+20 hidratação), leite 12 (+15 hidratação/+5 saciedade), sabonete 8 (+25 higiene), shampoo 15 (+35 higiene), bola 60 (+8 alegria), skate 5 diamantes (+12 alegria), astronauta 150 moedas. Não inclui ainda todos os recursos gráficos. IDs estáveis independentes de nomes de arquivo; confirmar imagens genéricas antes de associá-las.

## Persistência e interface
GameSave v2 contém carteira e inventário. Operações alteram o estado em memória na thread principal; a UI deve chamar UnitySaveController.TrySave após sucesso e tratar falha de gravação, sem repetir automaticamente a compra. Autosave permanece como proteção adicional. Ainda não há transação durável garantida no instante da compra, sincronização online ou proteção contra edição manual do save local. Não prometer antifraude de compras reais. A próxima etapa deve ampliar o catálogo, vincular sprites, implementar guarda-roupa e progressão.

## Testes
EconomySmoke verifica compra, saldo insuficiente, quantidade inválida, pilha cheia, gemas, duplicatas, consumo, sono, brinquedo, cooldown, roupa e migração. SaveSmoke deve verificar carteira/inventário no round-trip. Sem Unity instalado ou compilador local neste ambiente; execução e validação Android pendentes.
