# Pandinha X

Jogo mobile de pet virtual 2D em Unity, com visual cartoon 3D pré-renderizado. Personagem: Panda. Interface PT-BR, orientação horizontal 16:9.

## Conceito aprovado
Interação por toque, moedas, itens, fome, sede, sono, higiene, alegria e saúde. Voz é funcionalidade desejada. Preservar identidade própria do Panda e usar a arte existente.

## Documentação oficial
- [Especificação funcional](docs/PROJETO.md)
- [Inventário de arte e pendências](docs/ARTE-E-PENDENCIAS.md)
- [Roteiro de implementação e testes](docs/ROADMAP.md)
- [Fluxo de abertura, conta e configurações](docs/FLUXO-DE-ABERTURA-E-CONTA.md)
- [Animações e efeitos visuais](docs/ANIMACOES-E-EFEITOS.md)
- [Áudio e vibração](docs/AUDIO-E-VIBRACAO.md)
- [Configurações e recompensas visuais](docs/CONFIGURACOES-E-RECOMPENSAS-VISUAIS.md)
- [Loja, inventário e cuidados](docs/LOJA-INVENTARIO-E-CUIDADOS.md)
- [Configuração Unity e gerador de cena](docs/CONFIGURACAO-UNITY.md)
- [Navegação e abertura: implementação inicial](docs/NAVEGACAO-E-ABERTURA.md)
- [Recompensas, missões e conquistas](docs/RECOMPENSAS-MISSOES-E-CONQUISTAS.md)
- [Guarda-roupa, níveis e experiência](docs/GUARDA-ROUPA-E-PROGRESSAO.md)
- [Backend SuperDB PandaX](docs/SUPERDB-PANDAX.md)
- [Inventário e economia](docs/INVENTARIO-E-ECONOMIA.md)
- [Salvamento local: implementação inicial](docs/SALVAMENTO-LOCAL.md)
- [Catálogo histórico das referências do Panda](docs/catalogo-panda.md)

## Estado verificado em 03/12/2026
170 arquivos gráficos em Assets/PandinhaX/Art, incluindo 15 brinquedos. Pasta VFX pronta, mas 15 imagens produzidas ainda não enviadas na verificação. O catálogo histórico de 66 fontes não é o inventário atual de sprites. Estrutura inicial Unity 6.3 LTS e gerador de cena adicionados. Boot.unity, configurações completas e APK ainda dependem da execução do Editor. O primeiro núcleo C# independente do Unity foi iniciado; testes de fumaça escritos, mas ainda não executados.

## Próxima etapa
Criar projeto Unity 2D na raiz sem sobrescrever arte. Definir versão LTS, orientação landscape, importadores e primeira cena jogável. Pendências artísticas não bloqueiam o MVP.

## Organização
- ArtSource/Panda: referências originais preservadas.
- Assets/PandinhaX/Art: sprites e cenários para integração.
- docs: planejamento e critérios de aceitação.
- tools e .github/workflows: processamento existente de imagens.

## Código antecipado
- `Assets/PandinhaX/Scripts/Core/`: estado serializável do Panda, necessidades, simulação do tempo, sono e carinho.
- `tests/CoreSmoke/`: verificações independentes, executar com `dotnet run --project tests/CoreSmoke/CoreSmoke.csproj` (SDK .NET 10). Ainda sem execução confirmada.

- `GameSave`, `GameSession`, `LocalSaveStore` e adaptadores Unity: salvamento local e recuperação de backup, configurações persistentes e autosave. Integração de cena, validação Android e testes executados continuam pendentes.

- `InventoryState`, `WalletState`, `ItemCatalog`, `EconomyService`: inventário, moedas, diamantes, compras e uso de itens; save v2 com migração. Catálogo lógico de 60 itens, testes anteriores aprovados no CI; validação da expansão e mapeamento de sprites pendentes.

Backend escolhido: SuperDB PandaX para autenticação e sincronização futura, mantendo save local offline.

## Catálogo de imagens

[Consulte todos os arquivos de arte e seus nomes anteriores](docs/catalogo-geral-imagens.md).

- `WardrobeService` e `ProgressionService`: trajes, seleção persistente, XP, níveis e recompensas; save v3. Integração visual e Android pendentes.

- `RewardService` e `RewardState`: calendário de 7 coletas, 5 missões diárias, 7 conquistas permanentes e save v4. UI e validação Unity pendentes.

- `NavigationService`, `OpeningFlow` e controladores Unity: cinco ambientes, fluxo de abertura e modais. Cenas e referências de sprites ainda não montadas.

- `Assets/PandinhaX/Editor/PandinhaSceneBuilder.cs`: menu Pandinha X > Montar cena inicial. Consulte as instruções de configuração Unity.

- `ItemPresentation` e `UnityItemPanel`: mapeamento de 59 imagens, loja, inventário e ações contextuais; gerador de cena atualizado, validação Unity pendente.

- `UnitySettingsPanel`, `UnityRewardPanel`, `UnityGiftCalendar` e gerador: preferências locais, missões/conquistas coletáveis e calendário com progresso real. Validação visual pendente.

- `UnityGameAudio`, `ProceduralGameAudio` e `FeedbackPolicy`: áudio global, loop e efeitos provisórios, volumes independentes e vibração opcional. Teste no Unity pendente.

- `UnityPandaAnimator`, `UnityPandaVfx` e `PandaReactionPolicy`: expressões, reações e efeitos com sprites existentes; validação Unity pendente.

- [Tutorial contextual e Puzzle de Frutas](docs/TUTORIAL-E-PUZZLE.md): interface inicial, campanha persistida e prêmios de primeira vitória, save v5.
