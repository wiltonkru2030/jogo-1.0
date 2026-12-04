# Tutorial contextual e Puzzle de Frutas
04/12/2026 — implementação inicial na main; ainda não executada no Unity.

## Tutorial
TutorialGuide e UnityTutorialGuide: banner não modal com cinco passos: carinho real, visita à cozinha, banheiro, quarto e guarda-roupa. Pular é permitido; refazer em Ajustes > Como jogar. Não obriga consumo, compra ou login. Conclusão persiste no save; se sair durante o tutorial não concluído, reinicia no primeiro passo. Recompensa diária automática aguarda conclusão ou dispensa. Tutorial não comprova uso de produtos em cada cômodo, apenas visita; instruções orientam o uso.

## Puzzle
Aproveita PuzzleBoard e as 100 configurações de PuzzleLevels existentes. Botão Puzzle na sala/lobby abre modal com tabuleiro 6x6, 7x7 ou 8x8, seleção de duas frutas adjacentes por toque, dica, metas, pontuação, movimentos, obstáculos, seis poderes, reiniciar e próxima fase. Foguete usa orientação padrão horizontal. Tabuleiro é redesenhado após resolução; animações de troca/queda e gesto arrastar ainda pendentes. Frutas do catálogo alimentar reaproveitadas com quatro ícones dedicados; nove imagens disponíveis, catálogo atual usa até oito tipos. Seis imagens de obstáculos e seis de poderes vinculadas. Partida em memória durante sessão; reabrir retoma a partida ativa, fechar o aplicativo descarta tabuleiro em andamento. Ao reabrir sem partida inicia a maior fase desbloqueada; mapa e seletor de fases anteriores ainda não existem.

## Economia e persistência
GameSave v5 migra v4 (e anteriores) sem apagar dados. PuzzleProgressState registra estrelas, recordes e desbloqueio; PuzzleCampaign registra apenas vitória real do próprio tabuleiro. Primeira vitória de cada fase concede 30 + 2*ID moedas (fase 1: 32, fase 100: 230), sem prêmio repetido em replay; valor provisório. Nenhuma compra real ou prêmio via rede. Salva resultado e carteira juntos; falha de gravação é informada, não equivale a confirmação durável. Carteira cheia impede registrar primeira vitória até liberar saldo. Sem proteção antifraude online; SuperDB não alterado.

## Testes e execução
PuzzleIntegrationSmoke testa tutorial, migração, vitória, prêmio único e persistência após nova sessão. PuzzleSmoke já cobre motor, poderes, obstáculos, objetivos e inicialização de 100 fases; não prova que todas as fases são equilibradas ou vencíveis. Menu Pandinha X > Montar cena inicial inclui tutorial e puzzle; não sobrescreve Boot.unity. Validar compilação, layout, toques, áudio, fases, save e Android no Unity. Próxima etapa: integração SuperDB (esquema seguro e autenticação/sincronização), depois voz, refinamento, APK e testes reais.
