# Backend escolhido — SuperDB PandaX
Decisão registrada em 03/12/2026: utilizar o projeto PandaX do SuperDB, conta indicada pelo responsável. Consulta somente leitura confirmou conexão e ausência de tabelas próprias do jogo; existem tabelas internas auth_* gerenciadas pelo SuperDB. Nenhuma tabela ou política foi criada nesta etapa. Nunca alterar auth_* ou duplicar o sistema de autenticação.

## Arquitetura
- Unity/C# continua executando a experiência local e salvando JSON offline; abrir e cuidar de Panda sem login ou internet.
- SuperDB será o backend PostgreSQL para identidade autenticada, recuperação de progresso, backup e sincronização entre dispositivos. Não depender do banco para carregar sprites, cenários, áudio ou catálogo básico.
- Não gravar uma atualização de necessidades a cada frame; sincronizar snapshots versionados em eventos controlados e com fila local, retry com backoff e operação idempotente.
- Antes de desenvolver integração REST/Auth, consultar documentação oficial do SuperDB e confirmar APIs, provedores de autenticação e suporte a fluxo mobile Unity; Google e Apple permanecem opções a validar.
- Proposta de modelagem futura: perfil vinculado ao identificador de Auth, progresso versionado por conta, registro de revisões/operações para evitar sobrescrita indevida. Catálogo local com IDs estáveis; catálogo remoto opcional apenas se necessário. Separar moeda virtual offline de qualquer economia online autoritativa futura.
- RLS em todas as tabelas de jogador, políticas específicas por proprietário autenticado, nenhuma leitura de progresso de outro usuário. Nunca inserir service key, senha, token ou credencial administrativa no Unity ou GitHub. Usar somente credenciais públicas de cliente quando a documentação confirmar.
- Vínculo visitante → conta não pode substituir automaticamente progresso existente; comparar revisão e oferecer recuperação ou resolução explícita. Não prometer que login por si só restaura dados.
- Proteção de crianças, minimização de dados, exclusão de conta, política de privacidade, testes de isolamento, conexão e conflito antes de publicar. Áudio do microfone permanece local por padrão.

## Ordem de implementação
1. Concluir núcleo local, inventário, catálogo, progressão e save.
2. Definir esquema de sincronização e revisar SQL/RLS com documentação oficial.
3. Criar migrations versionadas no GitHub e aplicar ao projeto PandaX mediante solicitação.
4. Implementar cliente Unity de autenticação/sincronização e testes em contas distintas.
5. Testar recuperação em segundo aparelho, logout, falha de rede, conflito e exclusão.
Não há backend implementado além do serviço Auth interno do SuperDB. Nenhuma chave foi consultada ou armazenada.
