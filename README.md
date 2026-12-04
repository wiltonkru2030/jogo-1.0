# Pandinha X

Jogo mobile de pet virtual 2D em Unity, com visual cartoon 3D pré-renderizado. Personagem: Panda. Interface PT-BR, orientação horizontal 16:9.

## Conceito aprovado
Interação por toque, moedas, itens, fome, sede, sono, higiene, alegria e saúde. Voz é funcionalidade desejada. Preservar identidade própria do Panda e usar a arte existente.

## Documentação oficial
- [Especificação funcional](docs/PROJETO.md)
- [Inventário de arte e pendências](docs/ARTE-E-PENDENCIAS.md)
- [Roteiro de implementação e testes](docs/ROADMAP.md)
- [Fluxo de abertura, conta e configurações](docs/FLUXO-DE-ABERTURA-E-CONTA.md)
- [Catálogo histórico das referências do Panda](docs/catalogo-panda.md)

## Estado verificado em 03/12/2026
170 arquivos gráficos em Assets/PandinhaX/Art, incluindo 15 brinquedos. Pasta VFX pronta, mas 15 imagens produzidas ainda não enviadas na verificação. O catálogo histórico de 66 fontes não é o inventário atual de sprites. Ainda não há projeto Unity completo, cenas, scripts de gameplay, testes executados ou APK.

## Próxima etapa
Criar projeto Unity 2D na raiz sem sobrescrever arte. Definir versão LTS, orientação landscape, importadores e primeira cena jogável. Pendências artísticas não bloqueiam o MVP.

## Organização
- ArtSource/Panda: referências originais preservadas.
- Assets/PandinhaX/Art: sprites e cenários para integração.
- docs: planejamento e critérios de aceitação.
- tools e .github/workflows: processamento existente de imagens.
