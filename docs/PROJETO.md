# Pandinha X — Especificação funcional v0.1
03/12/2026. Planejamento, não funcionalidades implementadas.

## Visão e identidade
Pet virtual mobile 2D com arte pré-renderizada cartoon 3D premium, Unity/C#, personagem Panda, Android primeiro, PT-BR, orientação horizontal 16:9. Usar a arte existente, preservar pelagem, olhos e proporções. Paleta: turquesa #67CBC5, rosa #F48EA5, creme #F4EBE8, grafite #353035, dourado #FFC966. Formas arredondadas, iluminação suave, interface intuitiva. Sala e quarto são referências visuais. Canvas 1920x1080 de referência, adaptável a áreas seguras e proporções mais largas, sem deformação. Logo na abertura; moedas/gemas no topo esquerdo, nível no centro, configurações à direita; necessidades laterais; navegação inferior e setas laterais. Separar cenário, personagem, itens e HUD. Controles reutilizáveis, legíveis, feedback ao tocar e estados desabilitados.

## Ambientes
- Sala: carinho, toque, brinquedos, reações e futuramente conversa.
- Cozinha: alimentação, bebidas, inventário e geladeira.
- Banheiro: sabonete, esponja, shampoo, escovação, enxágue e secagem.
- Quarto: dormir, acordar, recuperar energia, iluminação.
- Guarda-roupa: experimentar e equipar trajes.
- Futuro: jardim (plantar/colher), sala de jogos, loja com cenário, floresta de bambu (aventuras).
Os cinco primeiros entram no MVP. Loja simples sem cenário exclusivo inicialmente. Móveis pintados no fundo não são objetos manipuláveis; versões isoladas e camadas de oclusão entram depois.

## Mecânicas
Seis necessidades 0–100: saciedade, hidratação, energia/sono, higiene, alegria e saúde. Barras maiores = melhor condição. Taxas de desgaste, recuperação e recompensas configuráveis; progresso offline limitado (proposta: 8h), sem morte do pet. Estados neutro, feliz, triste, irritado, sonolento, assustado, surpreso, piscada, aceno, corrida, caminhada, dança e pulo. Usar respiração suave, troca de poses e normalização de pivô/escala; poses independentes não são animações contínuas prontas. Bloquear ações incompatíveis; evitar perder o traje equipado ao reagir.
Toque na cabeça, barriga e patas; arrastar item até alvo ou botão acessível. Feedback visual e sonoro desacoplado. Inventário por ID estável, categoria, sprite, quantidade, preço, efeito e desbloqueio. Consumir apenas após ação válida; brinquedos reutilizáveis; roupas equipáveis. Compra e equipar são ações distintas. Trajes atuais são imagens de corpo inteiro, não peças separadas. Moedas, gemas, experiência, níveis, recompensas e loja; impedir saldo/estoque negativo; sem cobrança real no MVP. Preços a balancear (ex.: maçã 10, água 5, bambu 5).
Higiene com progresso ao esfregar, espuma e água em camadas; sono recupera energia com tempo, sem duplicar progresso ao reabrir. Voz futura: pedir microfone apenas quando acionado, gravação/reprodução local com efeito divertido, sem enviar áudio por padrão; sincronização labial posterior. Missões, conquistas, recompensa diária, minijogos e desbloqueios após MVP. Ideias a validar: personalidade evolutiva, diário, casa personalizável e aventuras.
Configurações: volume de música/efeitos separados, vibração, notificações se implementadas, idioma PT-BR inicial, perfil, salvar, ajuda, privacidade; pausa, voltar, fechar, confirmar, microfone e câmera conforme disponibilidade. Não apresentar botão sem ação.

## Arquitetura proposta
Unity 2D, C#, Canvas responsivo, cenas/prefabs, ScriptableObjects para catálogo e balanceamento; Runtime, Editor, Tests, Scenes, Prefabs, Data. Separar estado do Panda, inventário, economia, navegação, áudio, partículas e persistência. JSON versionado local em persistentDataPath, gravação temporária/backup, recuperação de dados inválidos, relógio UTC e limite offline. Sem servidor ou conta obrigatórios no MVP; nuvem posterior a decidir. Atlas por categoria, compressão com alpha, carregamento sob demanda, pooling de partículas, preservar originais. Medir memória, FPS e toque em Android real; meta 60 FPS quando suportado, 30 estáveis em aparelhos modestos. Licenças e privacidade infantil precisam revisão antes de publicar.

## Fluxo de abertura e conta
Ver [especificação detalhada](FLUXO-DE-ABERTURA-E-CONTA.md). Splash, loading real, boas-vindas no primeiro acesso, sala de estar diretamente, tutorial contextual e recompensa diária quando disponível. Login opcional em Configurações → Minha conta, visitante offline por padrão. Nuvem e provedores são expansão; microfone somente no contexto da função de voz.
