# Inventário e pendências de arte
Verificação em 03/12/2026, main 667b219fb7dc192a992debdb11fdc1218f6c9df8. Contagem por extensão; não comprova conteúdo distinto ou qualidade.

| Pasta em Assets/PandinhaX/Art | Imagens |
|---|---:|
| Panda | 76 |
| Icons | 40 |
| Environments | 5 |
| Logo | 2 |
| Food | 19 |
| Drinks | 5 |
| Hygiene | 8 |
| Toys | 15 |
| VFX | 0 |
| Total | 170 |

VFX: pasta pronta; 15 PNG produzidos fora do Git aguardam envio. Total após upload: 185. Catálogo antigo de 66 fontes é histórico. Não confundir quantidade de arquivos com animações finalizadas.

## Ícones pendentes — 31
Ambientes (3): jardim, sala de jogos, mapa de aventuras. Reutilizar casa para sala, roupas para guarda-roupa, e loja existente.
Configurações (12): engrenagem, som ligado/desligado, música ligada/desligada (nota riscada), notificações ligadas/silenciadas, vibração, idioma, perfil, salvar, ajuda.
Controles (16): seta esquerda/direita, fechar, confirmar, adicionar, diminuir, jogar, pausar, reiniciar, cadeado fechado/aberto, informações, microfone ligado/desligado, câmera, sair.
Estilo cartoon 3D, controles simples e legíveis, PNG alpha 1:1, 1024px original desejado, exportar 128–256px conforme uso.

## VFX — 15
Corações, brilho mágico, estrelas, bolhas, espuma, gotas, respingo, ZZZ, poeira, confetes, notas musicais, lágrimas, raio, fumaça mágica, aura de evolução. PNG 512×512. Validar alpha/bordas; parte veio de folha de sprites. Animar no Unity com Particle System, escala e opacidade. Extrair partículas individuais se necessário.

## Alimentos e itens
20 alimentos planejados: maçã, banana, morango, melancia, uva, bambu, cenoura, brócolis, milho, salada, hambúrguer, pizza, batata frita, sanduíche, macarrão, donut, cupcake, sorvete, chocolate, bolo. Identificar visualmente o item faltante dentre os 19 arquivos.
Bebidas: água, leite, suco de laranja, milkshake, suco de bambu.
Higiene: sabonete, esponja, shampoo, escova, pasta, toalha, secador, espuma.
Brinquedos: ursinho, bola, carrinho, patinho, torre de argolas, tambor, pipa, foguete, trem, cubo mágico, robô, avião, skate, violão, controle. Confirmar correspondência dos nomes genéricos.

## Poses especializadas
Comer (abrir boca/mastigar/fechar), beber, banho/esfregar/enxaguar, escovar dentes, secar pelos, deitar/dormir/acordar, segurar brinquedos, reações com roupas. Futuro: fonemas, caminhada/corrida/pulo/dança consistentes. Manter câmera, proporções, escala, iluminação, pivôs nos pés e fundos transparentes. Reaproveitar poses compatíveis; não forçar sequência incoerente.

## Móveis e decorações — 30 propostos
Sofá, poltrona, tapete, mesa lateral, rack, estante, quadro, vaso de bambu, luminária de sala, cortina, geladeira, fogão, bancada, cadeira, mesa de refeições, pia de cozinha, banheira, pia de banheiro, espelho, toalheiro, banquinho, cama, cobertor, travesseiro, criado-mudo, luminária de lua, armário, cabideiro, espelho de corpo inteiro, caixa de brinquedos.
Para móveis manipuláveis: fundo sem móvel, objeto isolado e camada frontal quando houver oclusão; estados aberto/fechado ou luz acesa/apagada. Não sobrepor móveis duplicados.

## Cenários adicionais — 4; minijogos — 5
Jardim, sala de jogos, loja, floresta de bambu. Minijogos propostos: pista de obstáculos, trilha de coleta, plataformas de salto, memória, ritmo. Cenários 16:9 com fundo completo, sem personagem/HUD. Produzir cenário de minijogo após prototipar mecânica.
Ícone do app: quadrado com Panda reconhecível, adaptável à máscara Android. Logo existente pode ser usada na abertura. Áudio: toque, carinho, recompensa, banho, alimentação, sono, navegação, música e minijogos; verificar licença.

## Validação
Preservar originais; identificar, padronizar nomes ASCII snake_case e IDs, conferir extensão real, dimensões, alpha, recortes, bordas verdes, margens, escala, duplicatas e licenças. Cenários JPG/PNG opacos; objetos PNG alpha. Renomear junto com referências e .meta quando existirem. Não bloquear MVP por pendências de arte.

## Complemento: abertura, conta e recompensa
Fundo splash 16:9, arte loading 16:9, Panda dando boas-vindas, Panda segurando microfone, baú fechado e aberto com moedas (reaproveitar existente quando adequado), calendário diário em componentes separados e ícone app (já listado). Ícones de sincronização, qualidade gráfica, tutorial e privacidade podem ser controles provisórios até produção final. Não duplicar o ícone app nem bloquear MVP. Ver [fluxo detalhado](FLUXO-DE-ABERTURA-E-CONTA.md).
