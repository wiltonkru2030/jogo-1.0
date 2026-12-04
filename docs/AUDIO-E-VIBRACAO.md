# Áudio global, efeitos e vibração
04/12/2026 — implementação inicial na main; execução no Unity e aparelho ainda não verificada.

## Serviço
UnityGameAudio controla dois AudioSources 2D independentes (música em loop e efeitos). A cena gerada inclui AudioListener e serviço ligado à sessão e abertura. Música inicia no lobby, restaura volume salvo, pausa em segundo plano e retoma ao voltar. Efeitos consultam preferências antes de tocar; volume zero silencia o canal. Volume de música limitado a 45% do ganho da fonte e efeitos a 65% para protótipo. Um efeito por vez e intervalo mínimo de 75 ms evitam acúmulo. Não solicita microfone ou acesso à rede.

## Arte sonora
Não havia áudio WAV/MP3/OGG no inventário do Git. ProceduralGameAudio sintetiza no aparelho loop ambiente original de 16 segundos e 14 efeitos curtos por notas/envelopes; não são gravações reais de mastigação, banho ou voz do Panda. Clips definitivos podem ser ligados no Inspector (ambientMusic e cues), com fallback procedural. Geração e cache em memória; validar latência, continuidade e volume no dispositivo. Não há arquivos de áudio externos nem licenças de terceiros adicionadas.

## Eventos
FeedbackCue / FeedbackPolicy: clique, troca de ambiente, carinho, alimentar, beber, higiene, brincar, traje, dormir, acordar, compra, recompensa, erro e evolução. Eventos de sucesso são disparados após operação válida e tentativa de salvar bem-sucedida; evolução detectada pelo nível observado. Vibração opcional apenas em recompensa e evolução, com intervalo mínimo de 1s, Android/iOS compatíveis fora do Editor; respeitar preferência e limitações do sistema. Não vibrar a cada toque. Sem garantia de duração de pulso específica (API nativa Handheld.Vibrate).

## Configurações e validação
Sliders de música e efeitos passam a controlar o serviço durante a execução. Vibração usa preferência persistente. Qualidade gráfica continua apenas preferência. AudioPolicySmoke testa mapeamento de ações, política de vibração e limites de volume; CI .NET não testa a reprodução Unity. Testar em Play Mode e Android: música, mudo, volumes independentes, retorno do segundo plano, ações recusadas, evolução, vibração ligada/desligada e desempenho. O gerador não sobrescreve Boot.unity existente. Sem alteração SuperDB. Próxima etapa: animações e efeitos visuais, depois tutorial/minijogo puzzle e voz.
