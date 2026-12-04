# Núcleo C# — Pandinha X

Código independente do Unity para facilitar testes e reaproveitamento.
- PandaState: seis necessidades, sono e horário UTC de atualização.
- PandaSimulation: passagem do tempo, limite offline, carinho, dormir/acordar e ponto interno para recuperação por itens.
- PandaBalance: valores iniciais ajustáveis, ainda não balanceados em gameplay.

Integração futura: salvar e restaurar PandaState junto do inventário e perfil; fornecer horário UTC real; conectar UI e sprites; chamar Advance antes de salvar ou realizar ações. A recuperação por itens é interna e deve ser ligada a uma transação de inventário válida, não a um botão que concede benefícios gratuitamente.

A perda de saúde é aproximação inicial que usa condição ao final do intervalo; ajustar após simulação e testes. Cooldown de carinho vale por sessão; caso haja recompensa econômica, persistir e validar regras separadamente. Não há Unity Editor ou APK validado nesta etapa.
