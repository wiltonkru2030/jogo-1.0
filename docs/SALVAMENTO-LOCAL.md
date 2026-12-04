# Salvamento local — implementação inicial
O núcleo usa GameSave (versão 4), GameSession, LocalSaveStore e um codec injetado. UnityGameSaveCodec usa JsonUtility e Application.persistentDataPath. UnitySaveController é um componente para a futura cena de bootstrap, ainda não ligado a uma cena. Não exige internet nem conta.

Campos: seis necessidades, sono, relógio UTC, volume de música/efeitos, vibração, notificações, idioma PT-BR, qualidade gráfica, ambiente, traje e conclusão de boas-vindas/tutorial. Inventário, moedas e gemas foram acrescentados no save v2, com migração do v1. XP e recompensa diária continuam pendentes. Ver [inventário e economia](INVENTARIO-E-ECONOMIA.md).

Arquivo pandinha-save.json; .tmp para gravação com flush e .bak para versão anterior. File.Replace substitui o principal mantendo backup; se o principal está inválido, o backup saudável não é sobrescrito. Versão futura não é apagada. Se ambas as cópias estiverem inválidas, ou uma gravação inicial tiver sido interrompida sem cópia confirmada, bloquear reset automático e mostrar recuperação no loading. Erros de IO devem ser tratados pela interface. O backup é local ao dispositivo, não protege contra desinstalação ou perda do aparelho.

GameSession restaura e aplica ausência uma vez, com teto provisório de 8h, e persiste ao iniciar. UnitySaveController tenta salvar a cada 30 segundos (ajustável), ao suspender/retomar e fechar; chamar TrySave após ações importantes. O encerramento abrupto do SO pode perder alterações desde o último save. Usar um controlador persistente único, em objeto raiz, no Unity. Se Session for null, não entrar no lobby; exibir LastError e permitir TryInitialize novamente. Consultar LoadSource para informar recuperação de backup. Configurações são dados persistentes, não controles de áudio ou notificações já implementados.

Testes de fumaça: primeiro acesso, round-trip, recuperação de backup, reparo, versões futuras e proteção de arquivos inválidos, ausência sem duplicação. Executar dotnet run --project tests/CoreSmoke/CoreSmoke.csproj (SDK 10). Codec de teste System.Text.Json; testar o codec real JsonUtility, File.Replace e Flush em Android/Unity separadamente. Não existe ainda confirmação de compilação, testes executados ou cena integrada. Próxima etapa: ampliar catálogo de consumíveis e integrar progressão.

Atualização v3: XP acumulado, intervalo de XP por carinho e validação de posse da roupa equipada. Migra v2 preservando carteira e inventário. Recompensa diária integrada no v4.

Atualização v4: calendário, missões e conquistas com histórico e marcas de coleta persistidos no mesmo snapshot da carteira. Migração preserva XP e demais dados. Ver [recompensas](RECOMPENSAS-MISSOES-E-CONQUISTAS.md).
