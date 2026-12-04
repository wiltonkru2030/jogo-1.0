# Inventário e economia — implementação inicial
Código C# independente do Unity. InventoryState, WalletState, ItemCatalog, EconomyService; acesso por GameSession.Economy.

## Regras
Novo perfil: 200 moedas, 10 diamantes, 3 maçãs, 3 águas, 2 sabonetes e 1 bola. Valores provisórios de balanceamento. Save v2 migra v1 uma vez, preservando estado do pet/configurações. Limite de saldo 1 bilhão por moeda, 999 por pilha e 500 IDs distintos; rejeita negativos e pilhas inválidas. Compras calculadas pelo catálogo, sem preço fornecido pela UI. Brinquedos, ferramentas de higiene reutilizáveis e trajes são únicos; consumíveis descontados apenas após ação válida com benefício. Não alimentar durante sono, nem consumir se a necessidade já estiver cheia (exceto quando outro benefício for aplicável). Brinquedos e ferramentas de higiene reutilizáveis, intervalo compartilhado de 10 segundos por sessão. Sem compras reais. Grant interno reservado aos futuros sistemas de recompensas. Compra de roupa não equipa; equipar será implementado depois. Regras por ambiente e gestos ainda serão ligadas à interface.

## Catálogo lógico planejado (60)
20 alimentos, 5 bebidas, 8 itens de higiene, 15 brinquedos e 12 trajes. Todos possuem IDs estáveis, nomes PT-BR, categoria e preço; consumíveis e reutilizáveis têm benefícios iniciais configurados. Ferramentas reutilizáveis: esponja, escova de dentes, toalha, secador. Consumíveis: sabonete, shampoo, pasta e espuma. Regras de sequência de banho/escovação são pendentes; por enquanto os benefícios são simplificados. Preços e benefícios em ItemCatalog.cs são provisórios. Falta identificar imagens genéricas, o alimento faltante e vincular sprites no Unity; não expor item sem arte definitiva como pronto para publicação.

## Persistência e interface
GameSave v2 contém carteira e inventário. Operações alteram o estado em memória na thread principal; a UI deve chamar UnitySaveController.TrySave após sucesso e tratar falha de gravação, sem repetir automaticamente a compra. Autosave permanece como proteção adicional. Ainda não há transação durável garantida no instante da compra, sincronização online ou proteção contra edição manual do save local. Não prometer antifraude de compras reais. A próxima etapa deve implementar guarda-roupa, progressão e vincular sprites.

## Testes
EconomySmoke verifica compra, saldo insuficiente, quantidade inválida, pilha cheia, gemas, duplicatas, consumo, sono, brinquedo, cooldown, roupa e migração. SaveSmoke deve verificar carteira/inventário no round-trip. CI anterior ao catálogo expandido passou (run 47248351269). CatalogSmoke acrescenta contagem, unicidade, categorias, benefícios e reutilização; nova execução ainda a confirmar. Validação Unity/Android pendente.

Atualização: save v3, ProgressionService e WardrobeService agora integrados. XP por uso bem-sucedido; compra e equipar são operações distintas. Corrigido cooldown dos reutilizáveis. Ver [guarda-roupa e progressão](GUARDA-ROUPA-E-PROGRESSAO.md).
