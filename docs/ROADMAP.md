# Roteiro de desenvolvimento — Pandinha X
03/12/2026. Todas as etapas de programação ainda pendentes no inventário inicial.

## MVP jogável offline
| Ordem | Entrega | Aceitação |
|---:|---|---|
| 1 | Projeto Unity 2D | Fixar versão LTS, Packages, ProjectSettings, .gitignore, .meta, cena inicial, landscape, Android; abrir sem erros |
| 2 | Importação e catálogo | Sprites/cenários, alpha, pivôs, IDs estáveis, detectar ausências |
| 3 | Identidade global e abertura | Logo, tema, Canvas 16:9 adaptável e áreas seguras |
| 4 | Navegação | Cinco ambientes reais com transições e estado compartilhado |
| 5 | Panda e toque | Pose neutra, respiração, piscada, carinho e reação sem salto de escala |
| 6 | Necessidades | Seis indicadores, desgaste configurável e recuperação |
| 7 | Salvamento | JSON versionado, persistência e recuperação; testar tempo negativo e limite offline |
| 8 | Inventário e economia | Quantidade, moedas, gemas, XP; transações válidas |
| 9 | Cozinha e higiene | Alimentar, beber e banho básico, feedback e consumo correto |
| 10 | Quarto e roupas | Dormir/acordar, energia, equipar e persistir trajes |
| 11 | Loja, nível e configurações | Compra com moedas, evolução e ajustes funcionais |
| 12 | APK Android | Testes EditMode/PlayMode, toque, layout, ciclo offline, desempenho, build e instalação real |

## Expansão
13. Poses especializadas, VFX, camada de cama/banheira e brinquedos animados.
14. Minijogo inicial, missões, recompensa diária e conquistas.
15. Jardim, loja visual, aventuras, móveis e coleções.
16. Voz local com permissão, áudio, acessibilidade, notificações opcionais.
17. Refinamento, ícone app, testes em aparelhos, licenças e publicação.

## Engenharia
Trabalhar na main, commits pequenos e descritivos, preservar 170 arquivos de arte. Não commitar Library, Temp, Logs, builds ou segredos. Registrar versão Unity e instruções. Código organizado e comentado onde regras não forem óbvias. MVP sem servidor obrigatório; usar placeholders temporários identificados quando necessário. Teste/build só concluído com evidência de execução. Revisar erros, UX, transições, desempenho, salvamento e consumo antes de release.
Decisões abertas: versão exata do Unity, balanceamento, monetização, nuvem, público-alvo, licenças e voz. Não impedem iniciar projeto e navegação.
