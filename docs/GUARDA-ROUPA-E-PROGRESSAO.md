# Guarda-roupa, níveis e experiência
Implementação inicial C# na main. Integração visual Unity pendente.

## Guarda-roupa
12 trajes cadastrados, mais aparência original gratuita. Compra não equipa; prévia não altera save; equipar exige posse e Panda acordado. Traje permanece salvo ao trocar ambiente ou fechar o jogo. IDs e caminhos dos 12 sprites principais e 10 variantes de expressão verificados no inventário Git. Quando não existir expressão correspondente, usar sprite principal do mesmo traje. A futura camada visual resolve esses caminhos no Editor e guarda referências de Sprite; não carregar caminhos Assets diretamente no aplicativo. A pose original é fallback quando traje inválido; validação do save remove seleção incompatível sem apagar itens. Não existe ainda renderização nem animação testada.

## Progressão
Nível inicial 1, máximo provisório 50. XP acumulado derivado de ações válidas: alimento/bebida +10, higiene +8, brinquedo +6, carinho +2 no máximo uma vez por minuto (usar GameSession.Pet para premiar). Compras, equipar e ações recusadas não dão XP. O intervalo reutilizável de 10s por sessão foi corrigido; esponja, escova, toalha e secador não são consumidos. Benefícios e XP são valores de jogo provisórios.

XP cumulativo para atingir nível L: 50 × (L-1) × L. Para 2: 100, 3: 300, 4: 600, 5: 1000. Ao subir cada nível, ganhar 25 × novo nível em moedas e um diamante a cada múltiplo de cinco. Recompensa creditada junto com XP no mesmo estado local, limitada ao saldo máximo. Sem XP/recompensas adicionais após nível máximo. Não foi adicionada restrição de nível às compras existentes; desbloqueios exclusivos por nível são expansão a balancear.

## Persistência e integração
GameSave v3: ProgressionState armazena TotalXp e LastPetXpAt. Migra v1→v2→v3, preservando dados válidos. Traje selecionado só permanece quando for original ou item possuído. GameSession expõe Wardrobe e Progression (a mesma instância utilizada por Economy). Usar UnitySaveController.TrySave após ações bem-sucedidas. Persistência em disco ainda depende da camada anterior, sem garantia de transação online. SuperDB permanece planejado para backup e autenticação posterior.

## Testes
ProgressionSmoke cobre aquisição/posse, prévia, roupa e fallback, sono, experiência, recompensas múltiplas, limite, intervalo de carinho e migração. Testes antigos adaptados ao save v3; validar pelo CI. Não considerar Unity/APK concluídos.
