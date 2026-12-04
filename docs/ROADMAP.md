# Roteiro de desenvolvimento — Pandinha X
03/12/2026. Inventário inicial: programação pendente. Atualização: núcleo de necessidades e sono em C# iniciado antes da configuração do editor; ainda sem compilação ou testes executados.

## MVP jogável offline
| Ordem | Entrega | Aceitação |
|---:|---|---|
| 1 | Projeto Unity 2D | Fixar versão LTS, Packages, ProjectSettings, .gitignore, .meta, cena inicial, landscape, Android; abrir sem erros |
| 2 | Importação e catálogo | Sprites/cenários, alpha, pivôs, IDs estáveis, detectar ausências |
| 3 | Identidade global e abertura | Logo, splash, loading real, boas-vindas, tema, Canvas 16:9 adaptável e áreas seguras; entrada direta no lobby sem login |
| 4 | Navegação | Cinco ambientes reais com transições e estado compartilhado |
| 5 | Panda e toque | Pose neutra, respiração, piscada, carinho e reação sem salto de escala |
| 6 | Necessidades | Seis indicadores, desgaste configurável e recuperação |
| 7 | Salvamento | JSON versionado, persistência e recuperação; testar tempo negativo e limite offline |
| 8 | Inventário e economia | Quantidade, moedas, gemas, XP; transações válidas |
| 9 | Cozinha e higiene | Alimentar, beber e banho básico, feedback e consumo correto |
| 10 | Quarto e roupas | Dormir/acordar, energia, equipar e persistir trajes |
| 11 | Loja, nível e configurações | Compra com moedas, evolução, ajustes funcionais e tutorial contextual |
| 12 | APK Android | Testes EditMode/PlayMode, toque, layout, ciclo offline, desempenho, build e instalação real |

## Expansão
13. Poses especializadas, VFX, camada de cama/banheira e brinquedos animados.
14. Minijogo inicial, missões, recompensa diária e conquistas.
15. Jardim, loja visual, aventuras, móveis e coleções.
16. Voz local com permissão, áudio, acessibilidade, notificações opcionais.
17. Refinamento, ícone app, testes em aparelhos, licenças e publicação.

Expansão online opcional: autenticação Google/Apple conforme plataforma, vinculação e backup na nuvem, recuperação, conflitos e exclusão de conta. Não bloqueia MVP nem publicação offline se os demais requisitos forem satisfeitos. Detalhes e testes em [Fluxo de abertura e conta](FLUXO-DE-ABERTURA-E-CONTA.md).

## Engenharia
Trabalhar na main, commits pequenos e descritivos, preservar 170 arquivos de arte. Não commitar Library, Temp, Logs, builds ou segredos. Registrar versão Unity e instruções. Código organizado e comentado onde regras não forem óbvias. MVP sem servidor obrigatório; usar placeholders temporários identificados quando necessário. Teste/build só concluído com evidência de execução. Revisar erros, UX, transições, desempenho, salvamento e consumo antes de release.
Decisões abertas: versão exata do Unity, balanceamento, monetização, nuvem, público-alvo, licenças e voz. Não impedem iniciar projeto e navegação.

## Antecipação do núcleo
Iniciados PandaState, PandaSimulation e PandaBalance em Assets/PandinhaX/Scripts/Core, mais testes de fumaça em tests/CoreSmoke e .gitignore. Etapas 5, 6 e 10 parcialmente antecipadas somente na lógica de domínio (carinho, necessidades e sono). Faltam inventário, economia, serialização em disco, integração visual, cenas e compilação. Nenhuma etapa completa ainda.

### Atualização: salvamento
Etapa 7 parcialmente implementada: modelo de save versionado, arquivos temporário/backup, proteção contra sobrescrita de versão futura, sessão offline, configurações e adaptadores Unity com autosave. Testes de fumaça ampliados, ainda não executados. Falta ligar ao bootstrap, validar JsonUtility/IO em Android e integrar economia/inventário ao save. Ver [SALVAMENTO-LOCAL](SALVAMENTO-LOCAL.md).

### Atualização: inventário e economia
Etapa 8 parcialmente implementada: carteira, pilhas, compras por moedas/gemas, consumo, brinquedos reutilizáveis, catálogo lógico inicial com 10 itens e migração de save v1 para v2. Faltam XP/níveis, catálogo completo, mapeamento de arte, equipar trajes, interface e testes executados. Ver [INVENTARIO-E-ECONOMIA](INVENTARIO-E-ECONOMIA.md).

### Atualização: catálogo e backend
Catálogo lógico expandido para 60 itens (20 alimentos, 5 bebidas, 8 higiene, 15 brinquedos, 12 trajes), ferramentas reutilizáveis e testes de catálogo. Identificação de imagens genéricas e associação de sprites ainda pendentes. SuperDB PandaX escolhido para autenticação e sincronização futura; banco consultado sem tabelas próprias, nenhuma alteração realizada. MVP offline preservado. Ver [SUPERDB-PANDAX](SUPERDB-PANDAX.md). Próxima etapa: guarda-roupa e progressão.

### Atualização: guarda-roupa e progressão
Código inicial de equipar/despir, prévia e caminhos de sprites existentes, XP por cuidado, 50 níveis provisórios, recompensas automáticas e save v3. Corrigido uso de identificador antigo no cooldown dos reutilizáveis, causa da falha CI anterior. Testes ampliados. Não concluídos: cena/UI, animações, balanceamento, Android. Ver [GUARDA-ROUPA-E-PROGRESSAO](GUARDA-ROUPA-E-PROGRESSAO.md). Próxima etapa: recompensa diária, missões e conquistas.

### Atualização: recompensas, missões e conquistas
Lógica inicial de sete coletas diárias sem perda de ciclo por ausência, cinco missões diárias e sete conquistas, contadores de ações válidas, proteção contra coletas repetidas e save v4. Testes de progressão anteriores aprovados (47249431475); novos testes a confirmar. UI, modais, integração de cena e sincronização SuperDB pendentes. Ver [documentação](RECOMPENSAS-MISSOES-E-CONQUISTAS.md). Próxima etapa: navegação, fluxo de abertura e configuração de cenas Unity, incluindo integração da loja visual.

### Atualização: navegação e abertura
Código inicial dos cinco ambientes, setas/menu, transições do fundo, splash/loading por etapas reais, boas-vindas, visitante, lobby e modal de prêmio diário. Rotas de conta/configurações, loja, inventário e conquistas preparadas, sem interfaces finais. Testes de recompensas anteriores aprovados. Novo NavigationSmoke a confirmar. Ver [NAVEGACAO-E-ABERTURA](NAVEGACAO-E-ABERTURA.md). Próxima etapa: configuração do projeto Unity e montagem automatizada da primeira cena com HUD, Panda e controles existentes.

### Atualização: base Unity e gerador
ProjectVersion.txt (6000.3.0f1), manifest de pacotes, UnityPandaHud, UnitySafeArea e PandinhaSceneBuilder adicionados. Geração da cena, importação, ProjectSettings restantes, .meta e testes Unity ainda dependem de abrir o Editor. Testes anteriores de navegação passaram (47250917324). Ver [CONFIGURACAO-UNITY](CONFIGURACAO-UNITY.md). Próxima etapa: interfaces funcionais de loja/inventário, ações de cuidado, guarda-roupa e configurações.

### Atualização: loja e inventário visual
Código dos painéis reutilizáveis, filtros, paginação, compra, uso por ambiente e equipar/despir, com 59 imagens associadas e cupcake faltante. Gerador atualizado. Ainda sem cena/Unity executados, sequência animada de cuidados e provador completo. Próxima etapa: configurações interativas, missões/conquistas visuais e calendário completo. Ver [LOJA-INVENTARIO-E-CUIDADOS](LOJA-INVENTARIO-E-CUIDADOS.md).

### Atualização: configurações e recompensas visuais
Gerador monta ajustes, Minha conta (visitante), ajuda, aviso de privacidade de desenvolvimento, missões, conquistas e calendário completo. Preferências persistentes, sem serviços reais de áudio/vibração/qualidade ainda; login SuperDB e tutorial interativo pendentes. Novos testes de ciclo e modal manual. Ver [documentação](CONFIGURACOES-E-RECOMPENSAS-VISUAIS.md). Próxima etapa: áudio, efeitos e vibração com aplicação de preferências, depois animações/VFX.

### Atualização: áudio global e vibração
Serviço Unity com música e efeitos separados, síntese provisória, preferências persistentes, eventos de cuidado/compra/prêmio/evolução, vibração opcional e pausa em segundo plano. Gerador atualizado. Validação Unity/Android pendente; voz/microfone e qualidade gráfica efetiva continuam pendentes. Ver [AUDIO-E-VIBRACAO](AUDIO-E-VIBRACAO.md). Próxima etapa: animações e VFX.

### Atualização: animações e efeitos
Controlador de apresentação separado do HUD, expressões por necessidades, respiração, piscada, reações de aceno/dança, traje preservado e pool de VFX. Dez sprites VFX ligados. Movimentos especializados e validação visual pendentes. Ver [ANIMACOES-E-EFEITOS](ANIMACOES-E-EFEITOS.md). Próxima etapa: tutorial contextual e integração do puzzle de frutas já iniciado, mantendo o SuperDB planejado.

### Atualização: tutorial e Puzzle de Frutas
Tutorial de cinco passos com opção de pular/refazer; gerador monta tabuleiro de toque, metas, seis poderes, dica, fases e recordes. Campanha de 100 fases existente integrada ao save v5 e à carteira. Mapa, animações de cascata, balanceamento, partida persistida e validação Unity pendentes. Ver [TUTORIAL-E-PUZZLE](TUTORIAL-E-PUZZLE.md). Próxima etapa: esquema e integração segura SuperDB PandaX.

Atualização: interação match-3 inspirada na mecânica de Homescapes, com identidade própria do Panda. Deslizar para direita/esquerda/cima/baixo troca apenas uma casa; três ou mais frutas em linha ou coluna validam a jogada. Sem combinação, troca retorna sem gastar movimento. Dois toques continuam disponíveis. Poderes direcionados usam toque no alvo. A interface anima a troca, mas a cascata ainda é redesenhada de uma vez. Testes de direção e limites no núcleo; toque/visual precisam ser validados no Unity.

### Atualização: animações de resolução match-3
PuzzleMove.Frames contém snapshots de antes/depois, casas removidas, pontuação e distância de queda por fruta. A interface reproduz cada etapa com expansão/desaparecimento, queda acelerada, reposição pelo topo e indicação de combo. Entradas bloqueadas durante a resolução; saída interrompe apenas a animação, vitória é registrada antes da reprodução. Reorganização final usa estado real do motor. Máscara limita a área do tabuleiro. Testes de 50 sementes/500 jogadas conferem continuidade, gravidade e soma dos pontos. Ainda pendem partículas elaboradas, animação de obstáculos, mapa de fases, balanceamento e validação Unity/Android. Próximo: mapa de fases e seleção/repetição das fases desbloqueadas.

### Atualização: mapa de fases
Jardim das frutas: cinco páginas de vinte nós em ordem serpenteante, com ícones reais de nível bloqueado, atual e concluído. Exibe total de fases concluídas e estrelas (máximo 300), estrelas por fase, recorde, meta e marca de desafio na seleção. Fases bloqueadas não aceitam seleção; iniciar outra fase exige pressionar Jogar após aviso de descarte da partida ativa. Continuar retoma a partida em memória. Repetir não concede moedas de primeira vitória novamente. Vitória pendente não pode ser substituída por nova partida. Botão Fases retorna ao mapa quando não há animação; Voltar ao Panda fecha modal. Save v5 permanece compatível, sem migração. Testes anteriores de cascata aprovados; mapa tem testes do núcleo, ainda exige revisão visual e toque no Unity. Nome Jardim das frutas e layout paginado são provisórios. Especiais integrados na atualização abaixo.

### Atualização: poderes especiais no tabuleiro
Campanha habilita modo boardPowers, separado do modo de cargas legado usado nos testes antigos. Quatro frutas em linha/coluna criam foguete horizontal/vertical; cinco criam arco-íris; cruzamento L/T cria coco. Uma peça por troca, prioridade 5 > cruzamento > 4. A peça substitui uma das frutas, cai junto com as demais e não conta como fruta normal na meta. Ativação por toque ou deslize gasta um movimento; ajudas manuais (martelo, patada e furacão) continuam usando cargas. Arco-íris com fruta vizinha remove a cor selecionada; toque escolhe a cor mais frequente. Dois foguetes limpam cruz, foguete+coco amplia para três linhas e três colunas, dois cocos explodem área de raio 3, arco-íris+especial replica efeito nas frutas da cor mais frequente, dois arco-íris limpam tabuleiro. Efeitos atingem outras peças especiais em cadeia, cada casa computada uma vez por resolução. Furacão preserva peças especiais. Snapshots transportam estados especiais e a UI usa ícones originais existentes, setas de orientação e a animação de cascata. Não concede simultaneamente uma carga de barra lateral. Balanceamento provisório; partículas de explosão específicas, refinamento gráfico e testes Unity/Android pendentes. PuzzleSpecialSmoke cobre geração, ativação, 16 pares, cadeia, arco-íris direcionado e preservação no furacão. Próxima etapa: balancear as fases e criar efeitos de explosão por poder.
