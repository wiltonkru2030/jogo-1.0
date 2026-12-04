# Ícones do Puzzle de Frutas — Pandinha X

Pasta oficial dos sprites exclusivos do minigame de puzzle, integrado ao jogo principal.

## Organização prevista

- `Frutas/`: laranja, pera, abacaxi e pessego.
- `Poderes/`: martelo de bambu, patada do panda, fruta arco-iris, foguete de bambu, coco explosivo e furacao de bambu.
- `Obstaculos/`: caixa de madeira, gelo, cerca de bambu, pedra, cipo e mel.
- `Interface/`: controles exclusivos do puzzle.
- `Progressao/`: níveis, eventos, resultados e recompensas especiais.

## Reaproveitamento

Referenciar os sprites existentes em `Assets/PandinhaX/Art/Food/` (maca, banana, morango, uva e melancia), `Assets/PandinhaX/Art/Icons/` (moedas, diamantes, coracao, estrela, bau, presente e interface), `Assets/PandinhaX/Art/Panda/` (expressoes) e `Assets/PandinhaX/Art/VFX/` (efeitos). Evitar duplicar recursos compartilhados.

## Padrão artístico e técnico

- Cartoon 3D, alinhado à identidade oficial: turquesa #67CBC5, rosa #F48EA5, creme #F4EBE8, grafite #353035 e dourado #FFC966.
- PNG RGBA, fundo realmente transparente, sem resíduos ou legendas; proporção quadrada.
- Nomes em português, minúsculos, sem acentos, com underscores.
- Importação Unity: Sprite (2D and UI), Single; agrupar em Sprite Atlas quando aplicável.

A pasta contém 48 ícones individuais. A folha de apresentação foi separada em [prévia do puzzle](../../../../../docs/referencias/previa_puzzle.png), fora dos assets do Unity. A validação visual e de importação no Unity permanece necessária.
