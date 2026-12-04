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
Obstáculos, objetivos por fruta, fases e desbloqueios, carteira compartilhada, salvamento e prevenção de recompensa duplicada, interface Unity, eventos de animação por etapa, integração de navegação e validação Android. Os poderes operam como cargas da partida, não como peças especiais que permanecem no tabuleiro. A UI ainda não está conectada ao motor.
