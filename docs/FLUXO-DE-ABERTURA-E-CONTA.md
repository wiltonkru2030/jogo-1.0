# Fluxo de abertura, conta e configurações — Pandinha X
03/12/2026. Especificação de desenvolvimento; não representa funcionalidades já implementadas.

## 1. Fluxo principal
Splash Screen → Loading → verificar primeiro acesso e save → boas-vindas (somente quando necessário) ou restaurar progresso → sala de estar com Panda → recompensa diária disponível e tutorial contextual, sem sobreposição de janelas.
Não usar botão Start nem exigir login ou internet para jogar. Retorno de suspensão não deve reiniciar a abertura desnecessariamente.

## 2. Splash Screen
- Primeira tela: logo oficial Pandinha X centralizada, fundo limpo, identidade visual oficial, horizontal 16:9.
- Entrada suave, duração desejada de 1 a 2 segundos quando possível, sem prolongar a espera artificialmente.
- Distinguir splash nativa do sistema/Unity da tela de marca controlada pelo jogo; não prometer exibição instantânea antes da inicialização da engine.

## 3. Loading inicial
- Arte do Panda, barra de progresso vinculada às etapas reais e textos PT-BR: "Carregando recursos...", "Preparando sua casa...", "Restaurando progresso...".
- Inicializar configurações, validar save local, aplicar progresso offline uma única vez, preparar sala, Panda, HUD e recursos essenciais. Carregar demais ambientes e áudios conforme necessidade.
- Verificar conectividade somente para funcionalidades online disponíveis; nunca impedir entrada por ausência de rede. Sincronização de conta não bloqueia a experiência local.
- Em falha recuperável, mostrar explicação e opção de tentar novamente ou continuar offline quando seguro; proteger dados existentes.

## 4. Primeiro acesso e tutorial
- Boas-vindas curtas com acesso a política de privacidade e termos aplicáveis, opção de recuperar conta se a função online existir, e continuar como visitante.
- Não pedir CPF, telefone, endereço ou cadastro extenso. Não pedir microfone na abertura.
- Registrar localmente conclusão do primeiro acesso e progresso do tutorial, sem confundir isso com consentimento legal. Revisar requisitos de idade, privacidade, consentimento parental e lojas antes de publicar; não presumir aceite obrigatório universal nem usar consentimento genérico como autorização de microfone.
- Tutorial dentro dos ambientes: carinho na sala, alimentação na cozinha, higiene no banheiro. Orientações curtas, possibilidade de repetir em Configurações, sem bloquear desnecessariamente o jogador.

## 5. Lobby / casa do Panda
- Destino direto após loading: sala de estar, Panda ao centro respirando, piscando e reagindo.
- HUD 16:9 adaptável: moedas e gemas no topo esquerdo, nível ao centro, engrenagem à direita, necessidades na lateral, navegação de ambientes na parte inferior; setas e deslize como alternativas.
- Ações do ambiente, inventário e loja acessíveis sem sair do fluxo principal. Manter estado e roupa equipada ao trocar de ambiente.

## 6. Recompensa diária
- Janela sobre o lobby somente quando houver recompensa não coletada, cerca de 1 segundo após entrada quando a interface estiver pronta e sem tutorial ou outro modal concorrente.
- Baú ou calendário, moedas virtuais, botão "Coletar", fechar e voltar ao jogo. Não exigir anúncio, compra ou login.
- Persistir dia/recompensa coletada e saldo de modo consistente, impedir coleta repetida por reinício ou toque duplo. Definir regra de dia, mudança de relógio e política offline nos testes. Não punir ausências com perda de itens.
- Recompensa diária é opcional na primeira versão, prevista na expansão conforme ROADMAP.

## 7. Login opcional e conta
Local: Configurações → Minha conta. No primeiro acesso, disponibilizar recuperação de conta somente quando implementada.
- Visitante é o padrão; save local e gameplay funcionam offline. Nenhum login obrigatório.
- Tela de conta: Panda/identidade visual, título "Proteja seu progresso!", explicação sobre backup de moedas, roupas, brinquedos e conquistas.
- Provedores propostos: Google (Android inicialmente), Apple quando plataforma e requisitos justificarem. "Continuar como visitante" ou voltar. Não criar formulário de cadastro extenso.
- Login não é backup por si só: implementar autenticação real, vínculo seguro da identidade local, armazenamento em nuvem, resolução de conflitos de save, sincronização idempotente, recuperação em outro aparelho e exclusão de conta/dados quando aplicável. Não sobrescrever automaticamente progresso local ou remoto; apresentar escolha clara em conflito.
- Mostrar estado de conexão/sincronização, erros compreensíveis, tentativa novamente, logout sem apagar dados indevidamente.
- MVP: save local, sem serviço de conta obrigatório. Backend de nuvem escolhido: SuperDB PandaX (ver [planejamento](SUPERDB-PANDAX.md)); provedores e integração mobile ainda a validar; não exibir botões de login funcionais fictícios. Vinculação online é etapa posterior, com revisão de privacidade infantil.

## 8. Voz e permissões
- Solicitar microfone somente na primeira utilização da conversa com Panda, após explicação: "Converse com Panda! Panda pode ouvir sua voz e repetir o que você falar de um jeito divertido."
- Opções "Permitir microfone" e "Agora não"; depois acionar permissão nativa do sistema, respeitar recusa e permitir abrir configurações do sistema se necessário.
- Sem acesso antes da autorização, sem gravação em segundo plano, com indicação visível ao gravar; processamento/reprodução local por padrão. Não enviar áudio sem decisão e base apropriadas. Negar microfone não impede jogar.
- Notificações e câmera, se implementadas, também solicitadas apenas no contexto de uso. Revisar requisitos específicos de público infantil antes de publicação.

## 9. Configurações completas
Menu reutilizável, controles acessíveis e persistência local.
| Opção | Função |
|---|---|
| Minha conta | Visitante, login opcional, recuperação e vinculação quando disponível |
| Sincronização | Estado e backup na nuvem quando implementado |
| Efeitos sonoros | Volume e ativação/desativação |
| Música | Volume independente e ativação/desativação |
| Vibração | Ligar/desligar em aparelhos compatíveis |
| Microfone | Permissão e função de voz |
| Notificações | Lembretes opcionais |
| Idioma | PT-BR inicial |
| Qualidade gráfica | Baixa, média, alta conforme recursos e desempenho medidos |
| Tutorial | Repetir instruções |
| Privacidade e termos | Documentos e controles aplicáveis |
| Ajuda e suporte | Orientações e canal real quando disponível |
| Sobre o jogo | Versão e créditos |
Não exibir opções sem efeito como disponíveis; indicar claramente recursos futuros. Ícones existentes e controles provisórios legíveis podem ser utilizados até a arte definitiva.

## 10. Arte adicional
- Fundo splash 16:9; arte loading 16:9; Panda dando boas-vindas e Panda com microfone (PNG transparente); baú fechado e baú aberto com moedas (PNG transparente); ícone app 1:1; componentes de calendário diário separados. Reaproveitar logo, baú existente, poses e ícones quando adequados. Não gerar HUD, texto de progresso ou botões como parte fixa da arte.
- As novas artes não bloqueiam o MVP: usar logo e cenário/pose existentes, componentes de interface Unity.

## 11. Aceitação e testes
- Instalação limpa: abre, carrega e entra como visitante sem internet e sem pedido de microfone.
- Segundo acesso: restaura progresso, configurações e tutorial sem repetir boas-vindas.
- Save inválido: recuperação segura/aviso sem crash nem perda silenciosa de dados.
- Loading real, sem progresso falso; UI responsiva em landscape e áreas seguras.
- Permissão recusada: jogo continua; sem gravação sem autorização.
- Recompensa: uma coleta por período definido, persistente e sem concorrência de modais.
- Quando nuvem estiver implementada: vínculo, recuperação em outro dispositivo, conflito de save, falha de rede, logout e exclusão testados.
- Testes e publicação somente após validação real. Nenhum fluxo de conta, voz ou recompensa é considerado implementado por este documento.
