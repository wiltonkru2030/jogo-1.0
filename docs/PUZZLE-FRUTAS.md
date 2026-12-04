# Puzzle de frutas — Pandinha X

## Motor atual
`PuzzleBoard` é independente do Unity; tabuleiro inicial 8×8, seis frutas, 25 movimentos, meta de 1500 pontos (balanceamento inicial). Trocas adjacentes sem combinação não consomem movimentos. Combinações de três ou mais, gravidade e cascatas; 10 pontos por fruta, multiplicador de cascata limitado a 5. Dica determinística e regeneração de tabuleiro sem saída.

## Poderes
| Poder | Origem nesta fase | Efeito |
|---|---|---|
| Martelo de bambu | 1 carga inicial | Uma fruta |
| Patada do panda | 1 carga inicial | Área 3×3, limitada ao tabuleiro |
| Fruta arco-íris | 5 ou mais em linha | Todas as frutas da cor selecionada |
| Foguete de bambu | 4 em linha | Linha ou coluna selecionada |
| Coco explosivo | Cruzamento L/T | Cruz com alcance de 2 casas |
| Furacão de bambu | 1 carga inicial | Embaralha, sem pontuar; regenera se necessário |

Apenas a combinação imediatamente após uma troca concede carga, com prioridade arco-íris > coco > foguete. Máximo de 99 cargas por tipo. Poderes consomem uma carga e não um movimento. Não há concessão por cascata ou pelo uso de outro poder. Cargas iniciais são provisórias para teste, não compras. O jogo termina ao atingir meta ou esgotar movimentos; vitória tem prioridade. Não é possível usar poder após o fim.

## Arte
Referenciar `Assets/PandinhaX/Art/Puzzle/Icons/catalogo.csv`. Não duplicar moedas, diamantes ou as frutas compartilhadas. Auditoria automática não é aprovação visual. Placa de nível precisa de arte sem número fixo.

## Pendências
Persistência da campanha e carteira compartilhada, salvamento e prevenção de recompensa duplicada, interface Unity, eventos de animação por etapa, integração de navegação e validação Android. Os poderes operam como cargas da partida, não como peças especiais que permanecem no tabuleiro. A UI ainda não está conectada ao motor.

## Objetivos e obstáculos
Cada partida pode configurar metas de coleta por fruta e posições de obstáculos. Vitória exige pontuação mínima, todas as metas de coleta e destruição de todos os obstáculos colocados. Frutas removidas por combinação, cascata ou poder contam uma vez; embaralhar não conta.

| Obstáculo | Resistência | Como recebe dano |
|---|---:|---|
| Caixa de madeira | 2 | Remoção na casa ou vizinha ortogonal |
| Bloco de gelo | 1 | Remoção na própria casa |
| Cerca de bambu | 2 | Remoção na casa ou vizinha ortogonal |
| Pedra | 3 | Efeito direto de poder na casa |
| Cipó | 1 | Remoção na própria casa |
| Mel | 2 | Remoção na própria casa |

Nesta implementação são camadas fixas sobre as casas: não bloqueiam troca, combinação nem gravidade. Cada camada recebe no máximo um dano por etapa de resolução; cascatas podem danificar outras camadas, mas não pedras. O furacão preserva posições, resistências e contadores. Regras e resistências são provisórias até balanceamento de fases. Fases com pedra precisam oferecer poderes suficientes; ainda não há garantia de solução de objetivos específicos. O motor informa durabilidade e quantidade restante; a representação visual ainda será implementada.

## Campanha inicial — 100 fases
O catálogo determinístico `PuzzleLevels` gera IDs de 1 a 100, tabuleiros de 6×6 a 8×8, 4 a 8 tipos de fruta, objetivos de pontuação/coleta e até 10 camadas de obstáculos. A cada décima fase existe uma variação de desafio. A dificuldade e as metas são provisórias: a inicialização jogável não prova que todas as metas são atingíveis.

`PuzzleCampaign` mantém em memória o maior nível liberado, melhores pontuações e estrelas. Só libera o próximo nível após vitória no tabuleiro criado pela campanha. Não registra duas vezes a mesma partida. Estrelas: uma por vitória, duas se atingir 150% da meta de pontos e três se atingir 200%. Como a vitória encerra a partida assim que os objetivos terminam, esses limiares precisam de balanceamento e eventual bônus por movimentos restantes.

Pedras não entram nas primeiras 100 configurações enquanto a disponibilidade de poderes não for validada; o pêssego permanece disponível no motor, mas não nas fases iniciais. Não há chefe com mecânica própria ainda. Progresso não sobrevive ao encerramento do app até a migração de save. A carteira ainda não é alterada.
